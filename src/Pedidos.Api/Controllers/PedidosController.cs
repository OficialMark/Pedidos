using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Pedidos.Application.DTOs.Requests;
using Pedidos.Application.DTOs.Responses;
using Pedidos.Application.UseCases.CancelPedido;
using Pedidos.Application.UseCases.CreatePedido;
using Pedidos.Application.UseCases.GetPedidoById;
using Pedidos.Application.UseCases.ListPedidos;
using Pedidos.Application.UseCases.PagarPedido;
using Pedidos.Domain.Enums;

namespace Pedidos.Api.Controllers;

[ApiController]
[Route("pedidos")]
public sealed class PedidosController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public PedidosController(IMediator mediator, IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }

    [HttpPost]
    [ProducesResponseType(typeof(PedidoResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PedidoResponseDto>> Create([FromBody] CreatePedidoRequest request, CancellationToken cancellationToken)
    {
        var command = _mapper.Map<CreatePedidoCommand>(request);
        var response = await _mediator.Send(command, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(PedidoResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PedidoResponseDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new GetPedidoByIdQuery(id), cancellationToken);
        return Ok(response);
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResultDto<PedidoResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResultDto<PedidoResponseDto>>> List(
        [FromQuery] ListPedidosRequest request,
        CancellationToken cancellationToken)
    {
        PedidoStatus? status = null;
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            if (!Enum.TryParse<PedidoStatus>(request.Status, true, out var parsedStatus))
            {
                return BadRequest(new { message = "Status deve ser um dos valores: Novo, Pago, Cancelado." });
            }

            status = parsedStatus;
        }

        var response = await _mediator.Send(
            new ListPedidosQuery(status, request.Page, request.PageSize),
            cancellationToken);

        return Ok(response);
    }

    [HttpPut("{id:guid}/cancelar")]
    [ProducesResponseType(typeof(PedidoResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PedidoResponseDto>> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new CancelPedidoCommand(id), cancellationToken);
        return Ok(response);
    }

    [HttpPost("{id:guid}/pagar")]
    [ProducesResponseType(typeof(PedidoResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PedidoResponseDto>> Pay(Guid id, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new PagarPedidoCommand(id), cancellationToken);
        return Ok(response);
    }
}
