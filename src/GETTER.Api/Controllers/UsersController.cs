using GETTER.Api.Responses;
using GETTER.Application.Common;
using GETTER.Application.Users.CreateUser;
using GETTER.Application.Users.DeleteUser;
using GETTER.Application.Users.EditUser;
using GETTER.Application.Users.GetUsers;
using GETTER.Application.Warehouses.GetWarehouses;
using GETTER.Domain.Users;
using Microsoft.AspNetCore.Mvc;

namespace GETTER.Api.Controllers;

[ApiController]
[Route("api/Users")]
public sealed class UsersController: ControllerBase
{
    private readonly CreateUserCommandHandler _createUserHandler;
    private readonly GetUsersQueryHandler _getUsersHandler;
    private readonly GetUserByIdQueryHandler _getUserByIdHandler;
    private readonly EditUserCommandHandler _editUserHandler;
    private readonly DeleteUserCommandHandler _deleteUserHandler;

    public UsersController(
        CreateUserCommandHandler createUserCommandHandler,
        GetUsersQueryHandler getUsersHandler,
        GetUserByIdQueryHandler getUserByIdHandler,
        EditUserCommandHandler editUserHandler,
        DeleteUserCommandHandler deleteUserHandler)
    {
        _createUserHandler = createUserCommandHandler;
        _deleteUserHandler = deleteUserHandler;
        _editUserHandler = editUserHandler;
        _getUsersHandler = getUsersHandler;
        _getUserByIdHandler = getUserByIdHandler;

    }

    // CREATE ----------
    [HttpPost]
    [ProducesResponseType<Id>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(CreateUserCommand command, CancellationToken cancellationToken)
    {
        var result = await _createUserHandler.Handle(command, cancellationToken);

        if (result.IsSuccess)
            return Ok(new Id(result.Value));

        int status = result.Error!.Code == UserErrors.UserEmailAlreadyExists.Code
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
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Edit(Guid id, EditUserCommand command, CancellationToken cancellationToken)
    {
        var result = await _editUserHandler.Handle(command with { Id = id }, cancellationToken);

        if (result.IsSuccess)
            return NoContent();

        int status = result.Error!.Code == UserErrors.UserNotFound.Code
            ? StatusCodes.Status404NotFound
            : StatusCodes.Status400BadRequest;

        return Problem(statusCode: status, title: result.Error.Code, detail: result.Error.Message);
    }

    // GET ----------
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        Result<IReadOnlyList<UserDto>> result = await _getUsersHandler.Handle(cancellationToken);

        return Ok(result.Value);
    }

    // GET[id] ----------
    [HttpGet("{id:guid}")]
    [ProducesResponseType<WarehouseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        Result<UserDto> result = await _getUserByIdHandler.Handle(id, cancellationToken);

        if (result.IsSuccess)
            return Ok(result.Value);

        return Problem(
            statusCode: StatusCodes.Status404NotFound, 
            title: result.Error!.Code, 
            detail: result.Error.Message);
    }
}
