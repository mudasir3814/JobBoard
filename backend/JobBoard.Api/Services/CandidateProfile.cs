using JobBoard.Api.Data;
using JobBoard.Api.DTOs;
using JobBoard.Api.FileStorage;
using JobBoard.Api.Interfaces;
using JobBoard.Api.Validation;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace JobBoard.Api.Services;

public sealed partial class Profiles(JobBoardContext db, IFileStorage files, IServiceProvider provider)
    : IProfilesService
{
    private static BoardError Stale() => new(409,"stale_version","The profile changed. Review the latest details.");
    private static BoardError Missing() => new(404,"missing","Resource unavailable.");
    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static void Check(long version, string tag)
    {
        if (string.IsNullOrEmpty(tag)) throw new BoardError(428,"version_required","Reload the profile first.");
        if (tag != $"\"{version}\"") throw Stale();
    }

    private async Task Commit()
    {
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { throw Stale(); }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState:"23505" })
        {
            throw Stale();
        }
    }

    private async Task Replace(IFormFile file, bool pdf, string? old, Action<string> assign)
    {
        await using var stream = file.OpenReadStream();
        var bytes = await Upload.ValidateAsync(stream,file.FileName,file.ContentType,pdf);
        var key = await files.Write(bytes,Path.GetExtension(file.FileName).ToLowerInvariant());
        try
        {
            assign(key);
            if (old != null) db.PendingFiles.Add(new() { StorageKey=old });
            await Commit();
        }
        catch (BoardError)
        {
            // A definite rollback leaves the original version intact. Ambiguous failures
            // are reconciled after the grace period to avoid deleting a committed file.
            try { await files.RemoveAsync(key); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            throw;
        }
        if (old != null) await Cleanup.Retry(provider, false);
    }

    private async Task<Entities.CandidateProfile> OwnCandidate(Guid id) =>
        await db.Candidates.FindAsync(id) ??
        throw new BoardError(409,"profile_missing","Profile unavailable. Contact support.");

    private static CandidateView View(Entities.CandidateProfile p) =>
        new(p.FullName,p.Headline,p.Skills,p.Education,p.Experience,p.ResumeKey != null,p.Version.ToString());

    public async Task<CandidateView> Candidate(Guid id) => View(await OwnCandidate(id));

    public async Task<CandidateView> SaveCandidate(Guid id, CandidateInput input, string tag)
    {
        var p = await OwnCandidate(id);
        Check(p.Version,tag);
        if (input.Skills.Any(string.IsNullOrWhiteSpace))
            throw new BoardError(400,"invalid_skills","Remove empty skills.");
        var skills = input.Skills.Select(s=>s.Trim()).ToArray();
        if (skills.Distinct(StringComparer.OrdinalIgnoreCase).Count() != skills.Length)
            throw new BoardError(400,"invalid_skills","Enter each skill once.");
        p.FullName = Clean(input.FullName);
        p.Headline = Clean(input.Headline);
        p.Education = Clean(input.Education);
        p.Experience = Clean(input.Experience);
        if (!skills.SequenceEqual(p.Skills)) p.Skills = skills;
        await Commit();
        return View(p);
    }

    public async Task<CandidateView> Resume(Guid id, IFormFile file, string tag)
    {
        var p = await OwnCandidate(id);
        Check(p.Version,tag);
        await Replace(file,true,p.ResumeKey,key=>p.ResumeKey=key);
        return View(p);
    }

    public async Task<byte[]> ReadResume(Guid id) =>
        await files.Read((await OwnCandidate(id)).ResumeKey ?? throw Missing());
}
