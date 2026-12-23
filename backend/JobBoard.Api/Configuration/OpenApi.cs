using JobBoard.Api.DTOs;
using Microsoft.OpenApi;

namespace JobBoard.Api.Configuration;

internal static class OpenApi
{
    public static void AddBoardDocumentation(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Job Board", Version = "v1",
                Description = "Accounts, jobs, applications and readiness. Versioned resources use ETag and If-Match. Uploads use multipart/form-data. Errors use application/problem+json."
            });
            options.UseOneOfForPolymorphism();
            options.SelectSubTypesUsing(type =>
                type==typeof(ICandidateRow) ? new[] {typeof(ApplicationView),typeof(AnonymousHistory)} :
                type==typeof(IApplicantRow) ? new[] {typeof(ApplicantSummary),typeof(AnonymousHistory)} :
                Type.EmptyTypes);
            options.OperationFilter<BearerOperation>();
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http, Scheme = "bearer", BearerFormat = "JWT"
            });
        });
    }
}

internal sealed class BearerOperation : Swashbuckle.AspNetCore.SwaggerGen.IOperationFilter
{
    public void Apply(OpenApiOperation operation, Swashbuckle.AspNetCore.SwaggerGen.OperationFilterContext context)
    {
        if (context.ApiDescription.ActionDescriptor.EndpointMetadata
            .OfType<Microsoft.AspNetCore.Authorization.IAuthorizeData>().Any())
        {
            foreach(var code in new[]{"401","403"})
                operation.Responses!.TryAdd(code,Problem());
            operation.Security = [new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", context.Document)] = []
            }];
        }
        foreach(var code in new[]{"400","404","409","429","500"})
            operation.Responses!.TryAdd(code,Problem());
        var path=context.ApiDescription.RelativePath!;
        if(context.ApiDescription.HttpMethod=="GET" && (path.EndsWith("/resume") || path.EndsWith("/logo")))
        {
            var response=operation.Responses!["200"];
            var media=path.EndsWith("/resume") ? new[]{"application/pdf"} : new[]{"image/png","image/jpeg","image/webp"};
            operation.Responses["200"]=new OpenApiResponse {
                Description=response.Description,
                Content=media.ToDictionary(t=>t,_=>new OpenApiMediaType {
                    Schema=new OpenApiSchema { Type=JsonSchemaType.String, Format="binary" }
                })
            };
        }
        OpenApiResponse Problem()=>new(){
            Description="Request failed",
            Content=new Dictionary<string,OpenApiMediaType>{
                ["application/problem+json"]=new(){
                    Schema=context.SchemaGenerator.GenerateSchema(typeof(Microsoft.AspNetCore.Mvc.ProblemDetails),context.SchemaRepository)
                }
            }
        };
    }
}
