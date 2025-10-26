namespace WebStore.ViewModels;
public class AddOrUpdateProductVm {
  public int? Id {get;set;}
  public string Sku {get;set;} = "";
  public string Name {get;set;} = "";
  public decimal Price {get;set;}
  public bool Active {get;set;} = true;
}
