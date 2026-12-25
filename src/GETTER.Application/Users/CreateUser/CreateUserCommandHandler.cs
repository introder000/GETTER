using GETTER.Application.Common;
using GETTER.Domain.Common;
using GETTER.Domain.Common.ValueObjects;
using GETTER.Domain.Users;

namespace GETTER.Application.Users.CreateUser;

public sealed record CreateUserCommand
{
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    public string? Email { get; init; }
    public string? Phone { get; init; }
}

public sealed class CreateUserCommandHandler
{
    private readonly IUserWriteRepository _UserRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateUserCommandHandler(IUserWriteRepository UserRepository, IUnitOfWork unitOfWork)
    {
        _UserRepository = UserRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateUserCommand command, CancellationToken cancellationToken)
    {
        try
        {
            Email email = Email.Create(command.Email);
            Phone phone = Phone.Create(command.Phone);

            bool exists = await _UserRepository.EmailExistsAsync(email, cancellationToken);

            if (exists) {
                return Result<Guid>.Failure(UserErrors.UserEmailAlreadyExists);
            }
            
            var user = User.Create(command.FirstName, command.LastName, email, phone);

            _UserRepository.Add(user);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(user.Id);
        }
        catch (DomainException ex) 
        {
            Result<Guid> res = Result<Guid>.Failure(ex.Error);
            return res;
        }
    }
}