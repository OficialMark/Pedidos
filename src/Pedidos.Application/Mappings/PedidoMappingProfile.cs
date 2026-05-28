using AutoMapper;
using Pedidos.Application.DTOs.Requests;
using Pedidos.Application.DTOs.Responses;
using Pedidos.Application.UseCases.CreatePedido;
using Pedidos.Domain.Entities;

namespace Pedidos.Application.Mappings;

public sealed class PedidoMappingProfile : Profile
{
    public PedidoMappingProfile()
    {
        CreateMap<CreateItemPedidoRequest, CreatePedidoItemCommand>();
        CreateMap<CreatePedidoRequest, CreatePedidoCommand>();

        CreateMap<ItemPedido, ItemPedidoResponseDto>();
        CreateMap<Pedido, PedidoResponseDto>();
    }
}
