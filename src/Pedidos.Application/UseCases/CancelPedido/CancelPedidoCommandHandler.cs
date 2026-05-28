using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Pedidos.Application.Common.Exceptions;
using Pedidos.Application.DTOs.Responses;
using Pedidos.Application.Interfaces;
using Pedidos.Domain.Exceptions;

namespace Pedidos.Application.UseCases.CancelPedido;

public sealed class CancelPedidoCommandHandler : IRequestHandler<CancelPedidoCommand, PedidoResponseDto>
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<CancelPedidoCommandHandler> _logger;

    public CancelPedidoCommandHandler(
        IPedidoRepository pedidoRepository,
        IMapper mapper,
        ILogger<CancelPedidoCommandHandler> logger)
    {
        _pedidoRepository = pedidoRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<PedidoResponseDto> Handle(CancelPedidoCommand request, CancellationToken cancellationToken)
    {
        var pedido = await _pedidoRepository.GetByIdAsync(request.PedidoId, cancellationToken);
        if (pedido is null)
        {
            _logger.LogWarning("Pedido {PedidoId} não encontrado para cancelamento.", request.PedidoId);
            throw new NotFoundException($"Pedido {request.PedidoId} não encontrado.");
        }

        try
        {
            pedido.Cancelar();
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Falha ao cancelar pedido {PedidoId}.", request.PedidoId);
            throw;
        }

        _pedidoRepository.Update(pedido);
        await _pedidoRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Pedido {PedidoId} cancelado com sucesso.", request.PedidoId);

        return _mapper.Map<PedidoResponseDto>(pedido);
    }
}
