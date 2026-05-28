using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Pedidos.Application.Common.Exceptions;
using Pedidos.Application.DTOs.Responses;
using Pedidos.Application.Interfaces;
using Pedidos.Domain.Exceptions;

namespace Pedidos.Application.UseCases.PagarPedido;

public sealed class PagarPedidoCommandHandler : IRequestHandler<PagarPedidoCommand, PedidoResponseDto>
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<PagarPedidoCommandHandler> _logger;

    public PagarPedidoCommandHandler(
        IPedidoRepository pedidoRepository,
        IMapper mapper,
        ILogger<PagarPedidoCommandHandler> logger)
    {
        _pedidoRepository = pedidoRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<PedidoResponseDto> Handle(PagarPedidoCommand request, CancellationToken cancellationToken)
    {
        var pedido = await _pedidoRepository.GetByIdAsync(request.PedidoId, cancellationToken);
        if (pedido is null)
        {
            _logger.LogWarning("Pedido {PedidoId} nao encontrado para pagamento.", request.PedidoId);
            throw new NotFoundException($"Pedido {request.PedidoId} nao encontrado.");
        }

        try
        {
            pedido.MarcarComoPago();
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Falha ao marcar pedido {PedidoId} como pago.", request.PedidoId);
            throw;
        }

        _pedidoRepository.Update(pedido);
        await _pedidoRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Pedido {PedidoId} marcado como pago.", request.PedidoId);
        return _mapper.Map<PedidoResponseDto>(pedido);
    }
}
