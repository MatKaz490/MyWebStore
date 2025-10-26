namespace WebStore.ViewModels;
public record ProductVm(int Id, string Sku, string Name, decimal Price, bool Active);
public record CreateProductDto(string Sku, string Name, decimal Price, bool Active);
