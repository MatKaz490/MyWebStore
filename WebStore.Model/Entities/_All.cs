namespace WebStore.Model.Entities;
public class Customer {
  public int Id { get; set; }
  public string FirstName { get; set; } = "";
  public string LastName  { get; set; } = "";
  public string Email     { get; set; } = "";
  public string? Phone    { get; set; }
  public ICollection<Address> Addresses { get; set; } = new List<Address>();
  public ICollection<Order> Orders { get; set; } = new List<Order>();
}
public class Address {
  public int Id { get; set; }
  public string Street { get; set; } = "";
  public string City   { get; set; } = "";
  public string PostalCode { get; set; } = "";
  public string Country { get; set; } = "";
  public int CustomerId { get; set; }
  public Customer Customer { get; set; } = default!;
}
public class Supplier {
  public int Id { get; set; }
  public string Name { get; set; } = "";
  public ICollection<Product> Products { get; set; } = new List<Product>();
}
public class Category {
  public int Id { get; set; }
  public string Name { get; set; } = "";
  public ICollection<Product> Products { get; set; } = new List<Product>();
}
public class Product {
  public int Id { get; set; }
  public string Sku { get; set; } = "";
  public string Name { get; set; } = "";
  public decimal Price { get; set; }
  public bool Active { get; set; } = true;
  public int? CategoryId { get; set; }
  public Category? Category { get; set; }
  public int? SupplierId { get; set; }
  public Supplier? Supplier { get; set; }
  public ProductStock? Stock { get; set; }
}
public class ProductStock {
  public int Id { get; set; }
  public int ProductId { get; set; }
  public Product Product { get; set; } = default!;
  public int Quantity { get; set; }
}
public class Order {
  public int Id { get; set; }
  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
  public int CustomerId { get; set; }
  public Customer Customer { get; set; } = default!;
  public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
  public Invoice? Invoice { get; set; }
}
public class OrderItem {
  public int Id { get; set; }
  public int OrderId { get; set; }
  public Order Order { get; set; } = default!;
  public int ProductId { get; set; }
  public Product Product { get; set; } = default!;
  public int Quantity { get; set; }
  public decimal UnitPrice { get; set; }
}
public class Invoice {
  public int Id { get; set; }
  public string Number { get; set; } = "";
  public DateTime IssuedAt { get; set; } = DateTime.UtcNow;
  public decimal TotalGross { get; set; }
  public int OrderId { get; set; }
  public Order Order { get; set; } = default!;
}
public class StationaryStore {
  public int Id { get; set; }
  public string Name { get; set; } = "";
  public string City { get; set; } = "";
  public ICollection<StationaryStoreEmployee> Employees { get; set; } = new List<StationaryStoreEmployee>();
}
public class StationaryStoreEmployee {
  public int Id { get; set; }
  public int StoreId { get; set; }
  public StationaryStore Store { get; set; } = default!;
  public string FirstName { get; set; } = "";
  public string LastName  { get; set; } = "";
  public DateTime HireDate { get; set; } = DateTime.UtcNow;
}
