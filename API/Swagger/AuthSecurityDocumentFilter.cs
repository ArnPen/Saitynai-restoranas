using System.Text.RegularExpressions;
using System.Net.Http;
using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace RestaurantApi.Swagger;

public partial class AuthSecurityDocumentFilter : IDocumentFilter
{
    public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
    {
        foreach (var description in context.ApiDescriptions)
        {
            var path = NormalizePath(description.RelativePath);
            if (!swaggerDoc.Paths.TryGetValue(path, out var pathItem) ||
                pathItem.Operations is null ||
                description.HttpMethod is null ||
                !pathItem.Operations.TryGetValue(new HttpMethod(description.HttpMethod), out var operation))
                continue;

            var metadata = description.ActionDescriptor.EndpointMetadata ?? [];
            var isAnonymous = metadata.OfType<IAllowAnonymous>().Any();
            var requiresAuthentication = !isAnonymous && metadata.OfType<IAuthorizeData>().Any();
            var requiresCsrf = description.HttpMethod.ToUpperInvariant() is not ("GET" or "HEAD" or "OPTIONS" or "TRACE");
            operation.Security ??= [];

            if (requiresAuthentication)
            {
                operation.Security.Add(requiresCsrf
                    ? CookieAndCsrfRequirement(swaggerDoc)
                    : CookieRequirement(swaggerDoc));
                operation.Security.Add(BearerRequirement(swaggerDoc));
            }
            else if (requiresCsrf)
            {
                operation.Security.Add(CsrfRequirement(swaggerDoc));
            }
        }
    }

    private static OpenApiSecurityRequirement CookieRequirement(OpenApiDocument document) =>
        new()
        {
            [new OpenApiSecuritySchemeReference("AccessCookie", document)] = []
        };

    private static OpenApiSecurityRequirement CookieAndCsrfRequirement(OpenApiDocument document) =>
        new()
        {
            [new OpenApiSecuritySchemeReference("AccessCookie", document)] = [],
            [new OpenApiSecuritySchemeReference("CsrfCookie", document)] = [],
            [new OpenApiSecuritySchemeReference("CsrfHeader", document)] = []
        };

    private static OpenApiSecurityRequirement CsrfRequirement(OpenApiDocument document) =>
        new()
        {
            [new OpenApiSecuritySchemeReference("CsrfCookie", document)] = [],
            [new OpenApiSecuritySchemeReference("CsrfHeader", document)] = []
        };

    private static OpenApiSecurityRequirement BearerRequirement(OpenApiDocument document) =>
        new()
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        };

    private static string NormalizePath(string? path)
    {
        var normalized = $"/{path?.TrimStart('/')}";
        return ParameterConstraintRegex().Replace(normalized, "{$1}");
    }

    [GeneratedRegex(@"\{([^}:]+):[^}]+\}")]
    private static partial Regex ParameterConstraintRegex();
}
