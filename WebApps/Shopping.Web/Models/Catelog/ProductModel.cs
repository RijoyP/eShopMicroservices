namespace Shopping.Web.Models.Catelog
{
    public class ProductModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public List<string> Category { get; set; } = new();
        public string Description { get; set; } = default!;
        public string ImageFile { get; set; } = default!;
        public decimal Price { get; set; }
    }
    public record GetProductByIdResponse(ProductModel Product);

    public record GetProductResponse(IEnumerable<ProductModel> Products);

}
