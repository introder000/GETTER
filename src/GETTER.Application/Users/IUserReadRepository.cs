using GETTER.Application.Users.GetUsers;
using System;
using System.Collections.Generic;
using System.Text;

namespace GETTER.Application.Users;

public interface IUserReadRepository
{
    Task<IReadOnlyList<UserDto>> GetAllAsync(CancellationToken cancellationToken);

    Task<UserDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
}
