using AutoMapper;
using WebStore.Model.Entities;
using WebStore.ViewModels;

namespace WebStore.Services.Mapping;
public class MainProfile : Profile
{
    public MainProfile()
    {
        CreateMap<Product, ProductVm>();
        CreateMap<AddOrUpdateProductVm, Product>();
    }
}
