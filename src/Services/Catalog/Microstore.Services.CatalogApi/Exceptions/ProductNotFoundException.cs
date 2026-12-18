namespace Microstore.Services.CatalogApi.Exceptions;

[Serializable]
internal sealed class ProductNotFoundException : NotFoundException
{
    public ProductNotFoundException(Guid id) : base("Product", id)
    {
    }
}
