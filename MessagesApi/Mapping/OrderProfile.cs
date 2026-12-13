using AutoMapper;
using MessagesApi.Models;

namespace MessagesApi.Mapping;

public class OrderProfile : Profile
{
    public OrderProfile()
    {
        CreateMap<CreateOrderDto, Order>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.IsCompleted, o => o.Ignore());

        CreateMap<UpdateOrderQuantityDto, Order>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.OrderDate, o => o.Ignore())
            .ForMember(d => d.ItemsCost, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.IsCompleted, o => o.Ignore())
            .ForMember(d => d.Comment, o => o.Ignore());

        CreateMap<UpdateOrderStatusDto, Order>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.OrderDate, o => o.Ignore())
            .ForMember(d => d.ItemsCount, o => o.Ignore())
            .ForMember(d => d.ItemsCost, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.Comment, o => o.Ignore());

        CreateMap<Order, OrderResponseDto>()
            .ForMember(d => d.Status,
                o => o.MapFrom(s => s.IsCompleted ? "виконано" : "не виконано"));
    }
}
