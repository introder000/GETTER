using GETTER.Application.Common;
using GETTER.Domain.Common;
using GETTER.Domain.Common.ValueObjects;
using GETTER.Domain.Users;

namespace GETTER.Application.Users.EditUser;

public sealed record EditUserCommand
{
    public Guid Id { get; init; }
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    public string? Email { get; init; }
    public string? Phone { get; init; }
}

public sealed class EditUserCommandHandler
{
    private readonly IUserWriteRepository _UserRepository;
    private readonly IUnitOfWork _unitOfWork;

    public EditUserCommandHandler(IUserWriteRepository UserWriteRepository, IUnitOfWork unitOfWork)
    {
        _UserRepository = UserWriteRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(EditUserCommand command, CancellationToken cancellationToken)
    {
        User? User = await _UserRepository.GetByIdAsync(command.Id, cancellationToken);

        if (User is null)
        {
            return Result<Guid>.Failure(UserErrors.UserNotFound);
        }

        try
        {
            Email email = Email.Create(command.Email);
            Phone phone = Phone.Create(command.Phone);
            User.Edit(command.FirstName, command.LastName, email, phone);
        }
        catch (DomainException ex)
        {
            return Result<Guid>.Failure(ex.Error);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(User.Id);
    }
}
