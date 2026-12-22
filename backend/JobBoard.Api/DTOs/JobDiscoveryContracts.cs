using JobBoard.Api.Services;

namespace JobBoard.Api.DTOs;

public sealed class DiscoveryQuery
{
    public string? Q { get; init; }
    public Guid? CategoryId { get; init; }
    public string? Location { get; init; }
    public string? JobType { get; init; }
    public decimal? MinSalary { get; init; }
    public decimal? MaxSalary { get; init; }
    public DateOnly? PostedFrom { get; init; }
    public DateOnly? PostedTo { get; init; }
    public string Sort { get; init; } = "newest";
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 12;

    public void Validate()
    {
        static bool Invalid(decimal? value) => value is decimal n &&
            (n < 0 || n >= 1000000000000m || decimal.Round(n,2)!=n);
        if (Page<1 || PageSize is <1 or >100 || Sort is not ("newest" or "salary" or "deadline")
            || JobType is not (null or "full-time" or "part-time" or "remote" or "internship")
            || Invalid(MinSalary) || Invalid(MaxSalary) || MinSalary>MaxSalary || PostedFrom>PostedTo
            || Q?.Contains('\0')==true || Location?.Contains('\0')==true)
            throw new BoardError(400,"invalid","Check the filters, sort and page values.");
    }
}

public sealed record PublicJob
{
    public required Guid Id { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required Guid CategoryId { get; init; }
    public required string Location { get; init; }
    public required string JobType { get; init; }
    public required decimal MinSalary { get; init; }
    public required decimal MaxSalary { get; init; }
    public required string[] RequiredSkills { get; init; }
    public required DateOnly DeadlineDate { get; init; }
    public required string CompanyName { get; init; }
    public required string? LogoUrl { get; init; }
    public required string CategoryName { get; init; }
    public required DateTimeOffset PostedAt { get; init; }
    public required string Availability { get; init; }
    public required string Version { get; init; }
}

public record DiscoveryPage(PublicJob[] Items,int Page,int PageSize,int Total);
