using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Pedidos.Application.Common.Exceptions;
using Pedidos.Application.DTOs.Responses;
using Pedidos.Application.Interfaces;

namespace Pedidos.Application.UseCases.GetPedidoById;

public sealed class GetPedidoByIdQueryHandler : IRequestHandler<GetPedidoByIdQuery, PedidoResponseDto>
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<GetPedidoByIdQueryHandler> _logger;

    public GetPedidoByIdQueryHandler(
        IPedidoRepository pedidoRepository,
        IMapper mapper,
        ILogger<GetPedidoByIdQueryHandler> logger)
    {
        _pedidoRepository = pedidoRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<PedidoResponseDto> Handle(GetPedidoByIdQuery request, CancellationToken cancellationToken)
    {
        var pedido = await _pedidoRepository.GetByIdAsync(request.PedidoId, cancellationToken);

        if (pedido is null)
        {
            _logger.LogWarning("Pedido {PedidoId} não encontrado.", request.PedidoId);
            throw new NotFoundException($"Pedido {request.PedidoId} não encontrado.");
        }

        return _mapper.Map<PedidoResponseDto>(pedido);
    }
}
