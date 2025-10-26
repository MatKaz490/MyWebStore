namespace WebStore.ViewModels;
public record CreateCategoryDto(string Name);
public record CreateSupplierDto(string Name);
public record CreateOrderItemDto(int ProductId, int Quantity, decimal UnitPrice);
public record CreateOrderDto(int CustomerId, CreateOrderItemDto[] Items);
