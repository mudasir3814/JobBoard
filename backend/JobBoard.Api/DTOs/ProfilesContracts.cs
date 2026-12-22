using System.ComponentModel.DataAnnotations;
namespace JobBoard.Api.DTOs;

public record CandidateInput(string? FullName, string? Headline, [Required] string[] Skills,
    string? Education, string? Experience);
public record CompanyInput([Required] string Name, [Required] string Description,
    [Required] string Location, string? Website);
public record CandidateView(string? FullName, string? Headline, string[] Skills, string? Education,
    string? Experience, bool HasResume, string Version);
public record CompanyView(string? Name, string? Description, string? Location, string? Website,
    string? LogoUrl, string Version);
