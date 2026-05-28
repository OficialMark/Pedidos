using MediatR;
using Microsoft.AspNetCore.Mvc;
using Pedidos.Application.DTOs.Requests;
using Pedidos.Application.DTOs.Responses;
using Pedidos.Application.UseCases.CreateItemPedido;
using Pedidos.Application.UseCases.DeleteItemPedido;
using Pedidos.Application.UseCases.GetItemPedidoById;
using Pedidos.Application.UseCases.ListItens;
using Pedidos.Application.UseCases.UpdateItemPedido;

namespace Pedidos.Api.Controllers;

[ApiController]
[Route("itens")]
public sealed class ItensController : ControllerBase
{
    private readonly IMediator _mediator;

    public ItensController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<ItemPedidoResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<ItemPedidoResponseDto>>> GetAll(CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new ListItensQuery(), cancellationToken);
        return Ok(response);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ItemPedidoResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ItemPedidoResponseDto>> Create(
        [FromBody] CreateItemPedidoRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateItemPedidoCommand(request.ProdutoNome, request.Quantidade, request.PrecoUnitario);
        var response = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ItemPedidoResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ItemPedidoResponseDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new GetItemPedidoByIdQuery(id), cancellationToken);
        return Ok(response);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ItemPedidoResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ItemPedidoResponseDto>> Update(
        Guid id,
        [FromBody] CreateItemPedidoRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateItemPedidoCommand(id, request.ProdutoNome, request.Quantidade, request.PrecoUnitario);
        var response = await _mediator.Send(command, cancellationToken);
        return Ok(response);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new DeleteItemPedidoCommand(id), cancellationToken);
        return NoContent();
    }
}
