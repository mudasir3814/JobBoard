using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace JobBoard.Api.DTOs;

public record Category(Guid Id, string Name);

public record Terms([Required] string Title, [Required] string Description,
    [property: JsonRequired] Guid CategoryId, [Required] string Location, [Required] string JobType,
    [property: JsonRequired] decimal MinSalary, [property: JsonRequired] decimal MaxSalary,
    [Required] string[] RequiredSkills, [property: JsonRequired] DateOnly DeadlineDate);

public record Managed(Guid Id, string Title, string Description, Guid CategoryId, string Location,
    string JobType, decimal MinSalary, decimal MaxSalary, string[] RequiredSkills, DateOnly DeadlineDate,
    string CompanyName, string? LogoUrl, string CategoryName, DateTimeOffset PostedAt, string Availability,
    string Version, int ApplicantCount, Guid EmployerId);

public record JobPage(Managed[] Items, int Page, int PageSize, int Total);
