using JobBoard.Api.DTOs;
using JobBoard.Api.Entities;
using JobBoard.Api.Services;

namespace JobBoard.Api.Validation;

public static class JobTerms
{
    public static void RequireCompany(CompanyProfile? company)
    {
        var missing = new Dictionary<string,string[]>();
        if (string.IsNullOrWhiteSpace(company?.Name)) missing["name"] = ["Add the company name."];
        if (string.IsNullOrWhiteSpace(company?.Description)) missing["description"] = ["Add a description."];
        if (string.IsNullOrWhiteSpace(company?.Location)) missing["location"] = ["Add the company location."];
        if (missing.Count > 0)
            throw new BoardError(409,"company_incomplete","Complete your company profile first.") { Errors=missing };
    }

    public static void Validate(Terms input, bool validCategory, DateTimeOffset now)
    {
        var errors = new Dictionary<string,string[]>();
        if (!validCategory) errors["categoryId"] = ["Choose a listed category."];
        if (input.JobType is not ("full-time" or "part-time" or "internship" or "remote"))
            errors["jobType"] = ["Choose a supported job type."];
        if (input.RequiredSkills.Length == 0 || input.RequiredSkills.Any(string.IsNullOrWhiteSpace))
            errors["requiredSkills"] = ["Enter at least one skill and remove blank entries."];
        static bool Valid(decimal amount) =>
            amount >= 0 && amount < 1000000000000m && decimal.Round(amount,2) == amount;
        if (!Valid(input.MinSalary)) errors["minSalary"] = ["Enter a nonnegative PKR amount with up to two decimals."];
        if (!Valid(input.MaxSalary) || input.MaxSalary < input.MinSalary)
            errors["maxSalary"] = ["Enter a valid PKR amount at least equal to the minimum."];
        if (input.DeadlineDate < Availability.Today(now))
            errors["deadlineDate"] = ["Choose today or later in Pakistan."];
        if (errors.Count > 0) throw new BoardError(400,"invalid","Check the job details.") { Errors=errors };
    }
}
