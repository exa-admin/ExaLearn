using System.Security.Claims;
using ExaLearn.Web.Components;
using ExaLearn.Web.Data;
using ExaLearn.Web.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

var builder = WebApplication.CreateBuilder(args);

// --- Database (Azure SQL via ConnectionStrings:Learning with Managed Identity, or local SQLite fallback) ---
var sqlConn = builder.Configuration.GetConnectionString("Learning");
if (string.IsNullOrWhiteSpace(sqlConn))
{
    sqlConn = builder.Configuration.GetConnectionString("DefaultConnection");
}

bool useSqlServer = !string.IsNullOrWhiteSpace(sqlConn);
builder.Services.AddDbContextFactory<ExaLearnDbContext>(options =>
{
    if (useSqlServer)
    {
        options.UseSqlServer(sqlConn, sql =>
        {
            sql.EnableRetryOnFailure(maxRetryCount: 3, maxRetryDelay: TimeSpan.FromSeconds(5), errorNumbersToAdd: null);
            sql.CommandTimeout(60);
        });
    }
    else
    {
        var dbPath = Path.Combine(builder.Environment.ContentRootPath, "exalearn-local.db");
        options.UseSqlite($"Data Source={dbPath}");
    }
});

// --- Authentication (Cookie + Google Gmail OAuth when ClientId/ClientSecret configured) ---
var googleClientId = builder.Configuration["Authentication:Google:ClientId"];
var googleClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
bool googleEnabled = !string.IsNullOrWhiteSpace(googleClientId) && !string.IsNullOrWhiteSpace(googleClientSecret);

var authBuilder = builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
})
.AddCookie(options =>
{
    options.LoginPath = "/login";
    options.LogoutPath = "/auth/logout";
    options.Cookie.Name = "ExaLearn.Auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.ExpireTimeSpan = TimeSpan.FromDays(14);
    options.SlidingExpiration = true;
});

if (googleEnabled)
{
    authBuilder.AddGoogle(options =>
    {
        options.ClientId = googleClientId!;
        options.ClientSecret = googleClientSecret!;
        options.CallbackPath = "/signin-google";
        options.SaveTokens = true;
    });
}

builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddHttpContextAccessor();

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

// --- Application Services ---
var dbInitState = new DatabaseInitState(useSqlServer ? "AzureSQL" : "SQLite");
builder.Services.AddSingleton(dbInitState);
builder.Services.AddScoped<FamilySessionService>();
builder.Services.AddScoped<LearningService>();
builder.Services.AddScoped<ParentService>();

// --- Blazor Interactive Server ---
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Initialize DB schema & curriculum in background with retries so Kestrel binds immediately and handles MSI sidecar warmup
_ = Task.Run(async () =>
{
    using var scope = app.Services.CreateScope();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<ExaLearnDbContext>>();

    if (useSqlServer)
    {
        await Task.Delay(TimeSpan.FromSeconds(3));
    }

    const int maxAttempts = 5;
    for (int attempt = 1; attempt <= maxAttempts; attempt++)
    {
        try
        {
            await using var db = await factory.CreateDbContextAsync();

            if (useSqlServer)
            {
                logger.LogInformation("Initializing Azure SQL Database (attempt {Attempt}/{Max})...", attempt, maxAttempts);
                await db.Database.ExecuteSqlRawAsync(
                    "IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = 'exalearn') EXEC('CREATE SCHEMA [exalearn]');");

                var tableExists = await db.Database
                    .SqlQueryRaw<int>("SELECT CASE WHEN OBJECT_ID('[exalearn].[Subjects]', 'U') IS NOT NULL THEN 1 ELSE 0 END AS [Value]")
                    .SingleAsync();

                if (tableExists == 0)
                {
                    logger.LogInformation("Creating ExaLearn tables in [exalearn] schema...");
                    var creator = db.Database.GetService<IRelationalDatabaseCreator>();
                    await creator.CreateTablesAsync();
                }
            }
            else
            {
                logger.LogInformation("Using local SQLite database for development.");
                await db.Database.EnsureCreatedAsync();
            }

            await CurriculumSeeder.SeedAsync(db);
            var lessonCount = await db.Lessons.CountAsync();
            dbInitState.MarkReady(lessonCount);
            logger.LogInformation("ExaLearn database ready with {Count} UK curriculum lessons.", lessonCount);
            return;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Database initialization attempt {Attempt}/{Max} failed.", attempt, maxAttempts);
            if (attempt == maxAttempts)
            {
                dbInitState.MarkError(ex.Message);
            }
            else
            {
                await Task.Delay(TimeSpan.FromSeconds(4 * attempt));
            }
        }
    }
});

app.UseForwardedHeaders();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

// --- Authentication Endpoints ---
app.MapGet("/auth/google-login", (HttpContext ctx) =>
{
    if (!googleEnabled)
    {
        return Results.Redirect("/login?notice=google-not-configured");
    }

    var props = new AuthenticationProperties { RedirectUri = "/" };
    return Results.Challenge(props, [GoogleDefaults.AuthenticationScheme]);
});

app.MapPost("/auth/email-login", async (HttpContext ctx) =>
{
    var form = await ctx.Request.ReadFormAsync();
    var email = form["email"].ToString().Trim().ToLowerInvariant();
    var name = form["name"].ToString().Trim();

    if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
    {
        return Results.Redirect("/login?error=invalid-email");
    }

    if (string.IsNullOrWhiteSpace(name))
    {
        name = email.Split('@')[0];
    }

    var claims = new List<Claim>
    {
        new(ClaimTypes.NameIdentifier, $"family:{email}"),
        new(ClaimTypes.Email, email),
        new(ClaimTypes.Name, name)
    };

    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
    await ctx.SignInAsync(
        CookieAuthenticationDefaults.AuthenticationScheme,
        new ClaimsPrincipal(identity),
        new AuthenticationProperties { IsPersistent = true });

    return Results.Redirect("/");
}).DisableAntiforgery();

app.MapGet("/auth/logout", async (HttpContext ctx) =>
{
    await ctx.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.Redirect("/login");
});

app.MapGet("/health", (DatabaseInitState state) => Results.Ok(new
{
    status = state.Status,
    app = "ExaLearn",
    database = state.Provider,
    googleAuthConfigured = googleEnabled,
    seededLessons = state.SeededLessons,
    error = state.Error
}));

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

public sealed class DatabaseInitState(string provider)
{
    public string Provider { get; } = provider;
    public string Status { get; private set; } = "initializing";
    public int SeededLessons { get; private set; }
    public string? Error { get; private set; }

    public void MarkReady(int seededLessons)
    {
        SeededLessons = seededLessons;
        Status = "healthy";
        Error = null;
    }

    public void MarkError(string error)
    {
        Status = "error";
        Error = error;
    }
}
