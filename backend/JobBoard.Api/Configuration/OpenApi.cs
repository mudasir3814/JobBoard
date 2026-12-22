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
                Description = "Infrastructure readiness. Versioned resources use ETag and If-Match. Uploads use multipart/form-data. Errors use application/problem+json."
            });
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http, Scheme = "bearer", BearerFormat = "JWT"
            });
        });
    }
}
