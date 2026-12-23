using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace JobBoard.Api.DTOs;

[JsonDerivedType(typeof(ApplicantSummary))]
[JsonDerivedType(typeof(AnonymousHistory))]
public interface IApplicantRow { }

public record ApplicantSummary(Guid Id,Guid JobId,string Title,string? FullName,string Status,
    DateTimeOffset SubmittedAt,bool ReadOnly,string Version) : IApplicantRow;

public record Review(Guid Id,Guid? JobId,string? Title,string Status,DateTimeOffset SubmittedAt,
    string Availability,bool ReadOnly,string Version,CandidateView Candidate,string? CoverLetter,bool ResumeAvailable)
    : ApplicationView(Id,JobId,Title,Status,SubmittedAt,Availability,ReadOnly,Version);

public record DecisionInput([Required] string Status);
