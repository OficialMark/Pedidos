using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Pedidos.Application.Common.Exceptions;
using Pedidos.Application.DTOs.Responses;
using Pedidos.Application.Interfaces;
using Pedidos.Domain.Exceptions;

namespace Pedidos.Application.UseCases.UpdateItemPedido;

public sealed class UpdateItemPedidoCommandHandler : IRequestHandler<UpdateItemPedidoCommand, ItemPedidoResponseDto>
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<UpdateItemPedidoCommandHandler> _logger;

    public UpdateItemPedidoCommandHandler(
        IPedidoRepository pedidoRepository,
        IMapper mapper,
        ILogger<UpdateItemPedidoCommandHandler> logger)
    {
        _pedidoRepository = pedidoRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ItemPedidoResponseDto> Handle(UpdateItemPedidoCommand request, CancellationToken cancellationToken)
    {
        var pedido = await _pedidoRepository.GetByItemIdAsync(request.ItemId, cancellationToken);
        if (pedido is null)
        {
            throw new NotFoundException($"Item {request.ItemId} nao encontrado.");
        }

        try
        {
            pedido.AtualizarItem(request.ItemId, request.ProdutoNome, request.Quantidade, request.PrecoUnitario);
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Falha ao atualizar item {ItemId}.", request.ItemId);
            throw;
        }

        _pedidoRepository.Update(pedido);
        await _pedidoRepository.SaveChangesAsync(cancellationToken);

        var itemAtualizado = pedido.Itens.First(item => item.Id == request.ItemId);
        _logger.LogInformation("Item {ItemId} atualizado e pedido {PedidoId} recalculado.", request.ItemId, pedido.Id);

        return _mapper.Map<ItemPedidoResponseDto>(itemAtualizado);
    }
}
