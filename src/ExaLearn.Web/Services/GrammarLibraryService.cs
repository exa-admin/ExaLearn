using System.Text.Json;
using ExaLearn.Web.Data;
using ExaLearn.Web.Data.Entities;
using ExaLearn.Web.Data.Grammar;
using Microsoft.EntityFrameworkCore;

namespace ExaLearn.Web.Services;

public sealed record GrammarSourceInfo(Guid Id,string Title,string School,int Year,int Edition);
public sealed record GrammarPaperInfo(string Id,string Title,string School,int Year,Guid? SourceId);
public sealed record SavedPaperMap(PaperMap Map,string[] Keys,bool UseCalculations);

public sealed class GrammarLibraryService(IDbContextFactory<ExaLearnDbContext> factory)
{
    public async Task<List<GrammarSourceInfo>> SourcesAsync(int family)
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.GrammarSources.AsNoTracking().Where(s=>s.FamilyAccountId==family).OrderBy(s=>s.Title)
            .Select(s=>new GrammarSourceInfo(s.Id,s.Title,s.School,s.Year,s.Edition)).ToListAsync();
    }
    public async Task<List<GrammarPaperInfo>> LibraryAsync(int family)
    {
        await using var db=await factory.CreateDbContextAsync();
        return await db.FamilyGrammarPapers.AsNoTracking().Where(p=>p.FamilyAccountId==family).OrderByDescending(p=>p.CreatedUtc)
            .Select(p=>new GrammarPaperInfo(p.Id,p.Title,p.School,p.Year,p.SourceId)).ToListAsync();
    }
    public async Task<GrammarPaper?> ResolveAsync(int family,string id)
    {
        if (!id.StartsWith("family-",StringComparison.Ordinal)) return GrammarCatalogue.Paper(id);
        await using var db=await factory.CreateDbContextAsync();
        var json=await db.FamilyGrammarPapers.Where(p=>p.Id==id && p.FamilyAccountId==family).Select(p=>p.PaperJson).SingleOrDefaultAsync();
        return json is null ? null : JsonSerializer.Deserialize<GrammarPaper>(json);
    }
    public async Task<string> SavePdfAsync(int family,string title,string school,int year,byte[] pdf,PaperMap map,string[] keys,bool calculations)
    {
        if (school is not ("reading" or "salisbury") || year is <3 or >6 || pdf.Length>GrammarPdf.MaxBytes || string.IsNullOrWhiteSpace(title) || title.Trim().Length>100)
            throw new InvalidDataException("Choose a title, school and year for the paper.");
        var allowed=GrammarStudio.For(school).Select(t=>t.Key).ToHashSet();
        keys=keys.Where(allowed.Contains).Distinct().ToArray();
        var spec=new SavedPaperMap(map,keys,calculations && map.Calculations.Length>0);
        if (keys.Length==0 && !spec.UseCalculations) throw new InvalidDataException("Choose at least one topic or calculation pattern.");
        var source=new GrammarSource { Id=Guid.NewGuid(),FamilyAccountId=family,Title=title.Trim(),School=school,Year=year,
            Document=pdf,MapJson=JsonSerializer.Serialize(spec),Edition=1 };
        await using var db=await factory.CreateDbContextAsync();
        db.GrammarSources.Add(source);
        var paper=CreateEdition(source,spec,[]);
        db.FamilyGrammarPapers.Add(paper);
        await db.SaveChangesAsync();
        return paper.Id;
    }
    public async Task<string> MixTopicAsync(int family,string school,int year,string key)
    {
        var topic=GrammarStudio.Find(key);
        if (topic is null || school is not ("reading" or "salisbury") || year is <3 or >6 || !topic.Available(school))
            throw new InvalidDataException("Choose an available topic for this school and year.");
        await using var db=await factory.CreateDbContextAsync();
        var prefix=$"family-{school}-{year}-{topic.Key}-";
        var last=await db.FamilyGrammarPapers.AsNoTracking().Where(p=>p.FamilyAccountId==family && p.Id.StartsWith(prefix))
            .OrderByDescending(p=>p.CreatedUtc).Select(p=>p.PaperJson).FirstOrDefaultAsync();
        var used=last is null ? [] : JsonSerializer.Deserialize<GrammarPaper>(last)!.Items.Select(q=>(q.Prompt,q.Figure)).ToHashSet();
        var bank=topic.Bank(year).ToArray();
        Random.Shared.Shuffle(bank);
        var items=bank.OrderBy(q=>used.Contains((q.Prompt,q.Figure))).Take(10).ToArray();
        var now=DateTime.UtcNow;
        var id=prefix+Guid.NewGuid().ToString("N");
        var paper=new GrammarPaper(id,school,year,$"{topic.Title} · {now:d MMM, HH:mm} UTC",10,topic.Method,items);
        db.FamilyGrammarPapers.Add(new() { Id=id,FamilyAccountId=family,School=school,Year=year,Title=paper.Title,
            PaperJson=JsonSerializer.Serialize(paper),CreatedUtc=now });
        await db.SaveChangesAsync();
        return id;
    }
    public async Task<(string Name, byte[] Pdf)> DocumentAsync(int family,Guid id)
    {
        await using var db=await factory.CreateDbContextAsync();
        var entry=await db.GrammarSources.AsNoTracking().Where(s=>s.Id==id && s.FamilyAccountId==family)
            .Select(s=>new {s.Title,s.Document}).SingleAsync();
        return (entry.Title+".pdf",entry.Document);
    }
    public async Task<string?> FollowUpAsync(int childId,string paperId)
    {
        if (!paperId.StartsWith("family-",StringComparison.Ordinal)) return null;
        await using var db=await factory.CreateDbContextAsync();
        var source=await (from p in db.FamilyGrammarPapers
                          join child in db.ChildProfiles on p.FamilyAccountId equals child.FamilyAccountId
                          where child.Id==childId && p.Id==paperId
                          select new {p.FamilyAccountId,p.SourceId}).SingleOrDefaultAsync();
        return source?.SourceId is Guid id ? await NextAsync(source.FamilyAccountId,id,paperId) : null;
    }
    public async Task<string> NextAsync(int family,Guid id,string? completedPaper=null)
    {
        for (int retry=0;;retry++)
        {
            await using var db=await factory.CreateDbContextAsync();
            var source=await db.GrammarSources.AsNoTracking().Where(s=>s.Id==id && s.FamilyAccountId==family)
                .Select(s=>new GrammarSource { Id=s.Id,FamilyAccountId=s.FamilyAccountId,Title=s.Title,School=s.School,
                    Year=s.Year,MapJson=s.MapJson,Edition=s.Edition }).SingleAsync();
            var last=await db.FamilyGrammarPapers.AsNoTracking().Where(p=>p.SourceId==id && p.FamilyAccountId==family)
                .OrderByDescending(p=>p.CreatedUtc).ThenByDescending(p=>p.Id).Select(p=>new {p.Id,p.PaperJson}).FirstOrDefaultAsync();
            if(completedPaper is not null && last is not null && last.Id!=completedPaper) return last.Id;
            var previous=last is null ? [] : JsonSerializer.Deserialize<GrammarPaper>(last.PaperJson)!.Items;
            db.Attach(source);
            source.Edition++;
            var paper=CreateEdition(source,JsonSerializer.Deserialize<SavedPaperMap>(source.MapJson)!,previous);
            db.FamilyGrammarPapers.Add(paper);
            try { await db.SaveChangesAsync(); return paper.Id; }
            catch (DbUpdateConcurrencyException) when (retry<4) { }
        }
    }
    private static FamilyGrammarPaper CreateEdition(GrammarSource source,SavedPaperMap spec,GrammarItem[] previous)
    {
        var random=Random.Shared;
        var previousKeys=previous.Select(i=>(i.Prompt,i.Figure)).ToHashSet();
        var queues=spec.Keys.Select(key=>
        {
            var pool=GrammarStudio.Find(key)!.Bank(source.Year).ToArray();
            random.Shuffle(pool);
            return new Queue<GrammarItem>(pool.OrderBy(q=>previousKeys.Contains((q.Prompt,q.Figure))));
        }).ToArray();
        random.Shuffle(queues);
        var items=new List<GrammarItem>();
        var position = 0;
        for(int i=0;i<10;i++)
        {
            if (spec.UseCalculations && (queues.Length==0 || i%3==0))
            {
                GrammarItem q;
                int tries=0;
                do
                {
                    var pattern=spec.Map.Calculations[random.Next(spec.Map.Calculations.Length)];
                    q=GrammarPdf.Variant(pattern,source.Year,random);
                } while ((items.Any(k=>k.Prompt==q.Prompt) || (tries<40 && previousKeys.Contains((q.Prompt,q.Figure)))) && ++tries<200);
                if (!items.Any(k=>k.Prompt==q.Prompt)) {items.Add(q);continue;}
            }
            if (queues.Length==0) throw new InvalidDataException("This pattern needs another topic to make ten different questions.");
            items.Add(queues[position++ % queues.Length].Dequeue());
        }
        var shuffled = items.ToArray();
        random.Shuffle(shuffled);
        var id="family-"+Guid.NewGuid().ToString("N");
        var paper=new GrammarPaper(id,source.School,source.Year,$"{source.Title} · Quiz {source.Edition}",10,
            $"Original practice based on the selected skills in {source.Title}.",shuffled);
        return new() { Id=id,SourceId=source.Id,FamilyAccountId=source.FamilyAccountId,School=source.School,Year=source.Year,
            Title=paper.Title,PaperJson=JsonSerializer.Serialize(paper),CreatedUtc=DateTime.UtcNow };
    }
}
