using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Pedidos.Application.DTOs.Responses;
using Pedidos.Application.Interfaces;
using Pedidos.Domain.Entities;

namespace Pedidos.Application.UseCases.CreatePedido;

public sealed class CreatePedidoCommandHandler : IRequestHandler<CreatePedidoCommand, PedidoResponseDto>
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<CreatePedidoCommandHandler> _logger;

    public CreatePedidoCommandHandler(
        IPedidoRepository pedidoRepository,
        IMapper mapper,
        ILogger<CreatePedidoCommandHandler> logger)
    {
        _pedidoRepository = pedidoRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<PedidoResponseDto> Handle(CreatePedidoCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Iniciando criação de pedido.");

        var itens = request.Itens
            .Select(item => new ItemPedido(item.ProdutoNome, item.Quantidade, item.PrecoUnitario))
            .ToList();

        var pedido = Pedido.Criar(request.ClienteNome, itens);

        await _pedidoRepository.AddAsync(pedido, cancellationToken);
        await _pedidoRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Pedido {PedidoId} criado com sucesso.", pedido.Id);

        return _mapper.Map<PedidoResponseDto>(pedido);
    }
}
