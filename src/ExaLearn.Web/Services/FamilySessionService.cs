using System.Security.Claims;
using ExaLearn.Web.Data;
using ExaLearn.Web.Data.Entities;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;

namespace ExaLearn.Web.Services;

public class FamilySessionService(
    IDbContextFactory<ExaLearnDbContext> dbFactory,
    AuthenticationStateProvider authStateProvider)
{
    private int? _selectedChildId;

    public event Action? OnStateChanged;

    public void NotifyStateChanged() => OnStateChanged?.Invoke();

    public async Task<FamilyAccount?> GetCurrentFamilyAsync()
    {
        var auth = await authStateProvider.GetAuthenticationStateAsync();
        var user = auth.User;
        if (user.Identity?.IsAuthenticated != true)
        {
            return null;
        }

        var email = user.FindFirst(ClaimTypes.Email)?.Value
                    ?? user.FindFirst("email")?.Value
                    ?? user.Identity.Name;

        if (string.IsNullOrWhiteSpace(email))
        {
            return null;
        }

        await using var db = await dbFactory.CreateDbContextAsync();
        var family = await db.FamilyAccounts
            .Include(f => f.Children.OrderBy(c => c.Id))
            .FirstOrDefaultAsync(f => f.Email == email);

        if (family is null)
        {
            var displayName = user.FindFirst(ClaimTypes.Name)?.Value ?? email.Split('@')[0];
            family = new FamilyAccount
            {
                Email = email,
                DisplayName = displayName,
                GoogleSubjectId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value,
                ParentPinHash = PinHasher.Hash("1234"),
                IsDefaultPin = true
            };
            db.FamilyAccounts.Add(family);
            await db.SaveChangesAsync();
        }

        return family;
    }

    public async Task<ChildProfile?> GetActiveChildAsync()
    {
        var family = await GetCurrentFamilyAsync();
        if (family is null || family.Children.Count == 0)
        {
            return null;
        }

        if (_selectedChildId.HasValue)
        {
            var match = family.Children.FirstOrDefault(c => c.Id == _selectedChildId.Value);
            if (match is not null)
            {
                return match;
            }
        }

        var defaultChild = family.Children.FirstOrDefault(c => c.IsDefaultActive) ?? family.Children[0];
        _selectedChildId = defaultChild.Id;
        return defaultChild;
    }

    public async Task SelectChildAsync(int childId)
    {
        var family = await GetCurrentFamilyAsync();
        if (family is null || family.Children.All(c => c.Id != childId)) return;
        _selectedChildId = childId;
        await using var db = await dbFactory.CreateDbContextAsync();
        var child = await db.ChildProfiles.FindAsync(childId);
        if (child is not null)
        {
            var siblings = await db.ChildProfiles
                .Where(c => c.FamilyAccountId == child.FamilyAccountId)
                .ToListAsync();
            foreach (var s in siblings)
            {
                s.IsDefaultActive = s.Id == childId;
            }
            await db.SaveChangesAsync();
        }
        NotifyStateChanged();
    }

    public async Task<int> GetUnpaidPointsAsync(int childId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.PointLedgerEntries
            .Where(e => e.ChildProfileId == childId && !e.IsPaidOut)
            .SumAsync(e => (int?)e.Points) ?? 0;
    }
}
