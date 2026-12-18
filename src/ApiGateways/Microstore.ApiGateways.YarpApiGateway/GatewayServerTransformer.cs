using Microsoft.OpenApi;
using MMLib.OpenApiForYarp.Abstractions;

public sealed class GatewayServerTransformer : IOpenApiDocumentTransformer
{
    public Task TransformAsync(
        OpenApiDocument document,
        OpenApiDocumentTransformerContext context,
        CancellationToken cancellationToken)
    {
        document.Servers =
        [
            new OpenApiServer
            {
                Url = "/"
            }
        ];

        return Task.CompletedTask;
    }
}
