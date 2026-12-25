using GETTER.Api.Responses;
using GETTER.Application.Common;
using GETTER.Application.Warehouses.CreateWarehouse;
using GETTER.Application.Warehouses.DeleteWarehouse;
using GETTER.Application.Warehouses.EditWarehouse;
using GETTER.Application.Warehouses.GetWarehouses;
using GETTER.Domain.Warehouses;
using Microsoft.AspNetCore.Mvc;

namespace GETTER.Api.Controllers;

[ApiController]
[Route("api/warehouses")]
public sealed class WarehousesController : ControllerBase
{
    private readonly CreateWarehouseCommandHandler _createWarehouseHandler;
    private readonly GetWarehousesQueryHandler _getWarehousesHandler;
    private readonly GetWarehouseByIdQueryHandler _getWarehouseByIdHandler;
    private readonly EditWarehouseCommandHandler _editWarehousesHandler;
    private readonly DeleteWarehouseCommandHandler _deleteWarehouseHandler;

    public WarehousesController(
        CreateWarehouseCommandHandler createWarehouseHandler, 
        GetWarehousesQueryHandler getWarehousesHandler,
        EditWarehouseCommandHandler editWarehousedHandler,
        GetWarehouseByIdQueryHandler getWarehouseByIdHandler,
        DeleteWarehouseCommandHandler deleteWarehouseHandler)
    {
        _createWarehouseHandler = createWarehouseHandler;
        _getWarehousesHandler = getWarehousesHandler;
        _getWarehouseByIdHandler = getWarehouseByIdHandler;
        _editWarehousesHandler = editWarehousedHandler;
        _deleteWarehouseHandler = deleteWarehouseHandler;
    }


    // CREATE ----------
    [HttpPost]
    [ProducesResponseType<Id>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<Id>> Create(CreateWarehouseCommand command, CancellationToken cancellationToken)
    {
        Result<Guid> result = await _createWarehouseHandler.Handle(command, cancellationToken);

        if (result.IsSuccess)
            return Ok(new Id(result.Value));

        int status = result.Error!.Code == WarehouseErrors.WarehouseSymbolAlreadyExists.Code
            ? StatusCodes.Status409Conflict
            : StatusCodes.Status400BadRequest;

        return Problem(
            statusCode: status, 
            title: result.Error.Code, 
            detail: result.Error.Message);
    }


    // EDIT ----------
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Edit(Guid id, EditWarehouseCommand command, CancellationToken cancellationToken)
    {
        Result<Guid> result = await _editWarehousesHandler.Handle(command with { Id = id }, cancellationToken);

        if (result.IsSuccess)
            return NoContent();

        int status = result.Error!.Code == WarehouseErrors.WarehouseNotFound.Code
            ? StatusCodes.Status404NotFound
            : StatusCodes.Status400BadRequest;

        return Problem(
            statusCode: status,
            title: result.Error.Code,
            detail: result.Error.Message);
        }


    // GET ----------
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<WarehouseDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        Result<IReadOnlyList<WarehouseDto>> result = await _getWarehousesHandler.Handle(cancellationToken);

        return Ok(result.Value);
    }


    // GET[id] ----------
    [HttpGet("{id:guid}")]
    [ProducesResponseType<WarehouseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WarehouseDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        Result<WarehouseDto> result = await _getWarehouseByIdHandler.Handle(id, cancellationToken);

        if (result.IsSuccess)
            return Ok(result.Value);

        return Problem(
            statusCode: StatusCodes.Status404NotFound, 
            title: result.Error!.Code, 
            detail: result.Error.Message);
    }


    // DELETE ----------
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id,CancellationToken cancellationToken)
    {
        Result<Guid> result = await _deleteWarehouseHandler.Handle(id, cancellationToken);

        if (result.IsSuccess)
            return NoContent();

        int status = result.Error!.Code == WarehouseErrors.WarehouseNotFound.Code
            ? StatusCodes.Status404NotFound
            : StatusCodes.Status400BadRequest;

        return Problem(
            statusCode: status, 
            title: result.Error!.Code, 
            detail: result.Error.Message);
    }
}
