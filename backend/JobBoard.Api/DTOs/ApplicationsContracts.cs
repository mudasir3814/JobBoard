using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace JobBoard.Api.DTOs;

public sealed class Submission
{
    [Required] public string CoverLetter { get; set; } = "";
    public IFormFile? Resume { get; set; }
}

[JsonDerivedType(typeof(ApplicationView))]
[JsonDerivedType(typeof(AnonymousHistory))]
public interface ICandidateRow { }

public record ApplicationView(Guid Id,Guid? JobId,string? Title,string Status,DateTimeOffset SubmittedAt,
    string Availability,bool ReadOnly,string Version) : ICandidateRow;
public record AnonymousHistory(Guid HistoryRef,string Status,DateOnly ApplicationDate) : ICandidateRow,IApplicantRow;
public record HistoryPage<T>(T[] Items,int Page,int PageSize,int Total);
