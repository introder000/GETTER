using GETTER.Domain.Common.ValueObjects;
using GETTER.Domain.Users;

namespace GETTER.Application.Users;

public interface IUserWriteRepository
{
    Task<bool> EmailExistsAsync(Email email, CancellationToken cancellationToken);
    void Add(User User);
    void Remove(User User);
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
}
