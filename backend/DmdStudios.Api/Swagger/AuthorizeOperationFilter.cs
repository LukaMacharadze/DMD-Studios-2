using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace DmdStudios.Api.Swagger;

public class AuthorizeOperationFilter : IOperationFilter
{
    public void Apply(
        OpenApiOperation operation,
        OperationFilterContext context)
    {
        var metadata = context.ApiDescription
            .ActionDescriptor.EndpointMetadata;

        var allowAnonymous = metadata
            .OfType<IAllowAnonymous>()
            .Any();

        var requiresAuthorization = metadata
            .OfType<IAuthorizeData>()
            .Any();

        if (allowAnonymous || !requiresAuthorization)
        {
            operation.Security =
                new List<OpenApiSecurityRequirement>();
        }
    }
}