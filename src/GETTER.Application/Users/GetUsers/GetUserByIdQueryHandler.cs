using GETTER.Application.Common;
using GETTER.Domain.Users;

namespace GETTER.Application.Users.GetUsers;

public sealed class GetUserByIdQueryHandler
{
    private readonly IUserReadRepository _UserReadRepository;

    public GetUserByIdQueryHandler(IUserReadRepository UserReadRepository)
    {
        _UserReadRepository = UserReadRepository;
    }

    public async Task<Result<UserDto>> Handle(Guid id, CancellationToken cancellationToken)
    {
        UserDto? User = await _UserReadRepository.GetByIdAsync(id, cancellationToken);

        return User is null
        ? Result<UserDto>.Failure(UserErrors.UserNotFound)
        : Result<UserDto>.Success(User);
    }
}
