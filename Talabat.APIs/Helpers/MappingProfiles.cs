using AutoMapper;
using Talabat.APIs.DTOs;
using Talabat.Core.Entities;
using Talabat.Core.Entities.Order_Aggregate;

using UserAddress = Talabat.Core.Entities.Identity.Address;
using OrderAddress = Talabat.Core.Entities.Order_Aggregate.Address;

namespace Talabat.APIs.Helpers
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            CreateMap<Product, ProductToReturnDto>()
                .ForMember(d => d.Brand, O => O.MapFrom(s => s.Brand.Name))
                .ForMember(d => d.Category, O => O.MapFrom(s => s.Category.Name))
                //.ForMember(d => d.PictureUrl, O => O.MapFrom(s => $"{"https://localhost:7141"}/{s.PictureUrl}"))
                .ForMember(d => d.PictureUrl, O => O.MapFrom<ProductPictureUrlResolver>());

            CreateMap<CustomerBasketDto, CustomerBasket>();
            CreateMap<BasketItemDto, BasketItem>();



            //CreateMap<AddressDto, OrderAddress>();
            ////CreateMap<AddressDto, OrderAddress>()
            ////    .ForMember(dest => dest.FirstName,
            ////               opt => opt.MapFrom(src => src.FName))
            ////    .ForMember(dest => dest.LastName,
            ////               opt => opt.MapFrom(src => src.LName));

            //CreateMap<UserAddress, AddressDto>().ReverseMap();



            // Order Address
            CreateMap<AddressDto, OrderAddress>();

            // User Address
            CreateMap<UserAddress, AddressDto>()
                .ForMember(d => d.FirstName, o => o.MapFrom(s => s.FName))
                .ForMember(d => d.LastName, o => o.MapFrom(s => s.LName));

            CreateMap<AddressDto, UserAddress>()
                .ForMember(d => d.FName, o => o.MapFrom(s => s.FirstName))
                .ForMember(d => d.LName, o => o.MapFrom(s => s.LastName));


            CreateMap<Order, OrderToReturnDto>()
                .ForMember(d => d.DeliveryMethod, O => O.MapFrom(s => s.DeliveryMethod.ShortName))
                .ForMember(d => d.DeliveryMethodCost, O => O.MapFrom(s => s.DeliveryMethod.Cost));


            CreateMap<OrderItem, OrderItemDto>()
                .ForMember(d => d.ProductId, O => O.MapFrom(s => s.Product.ProductId))
                .ForMember(d => d.ProductName, O => O.MapFrom(s => s.Product.ProductName))
                .ForMember(d => d.PictureUrl, O => O.MapFrom(s => s.Product.PictureUrl))
                .ForMember(d => d.PictureUrl, O => O.MapFrom<OrderItemPictureUrlResolver>());

        }
    }
}
