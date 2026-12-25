using GETTER.Application.Users;
using GETTER.Application.Users.GetUsers;
using Microsoft.EntityFrameworkCore;


namespace GETTER.Infrastructure.Database.Repositories;

internal sealed class UserReadRepository : IUserReadRepository
{
    private readonly AppDbContext _db;
    public UserReadRepository(AppDbContext db)
    {
        _db = db;
    }
    public async Task<IReadOnlyList<UserDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _db.Users
            .AsNoTracking()
            .OrderBy(u => u.LastName)
            .Select(u => new UserDto(
                u.Id,
                u.FirstName,
                u.LastName,
                u.Email.Value,
                u.Phone.Value))
            .ToListAsync(cancellationToken);
    }
    public async Task<UserDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _db.Users
             .AsNoTracking()
             .Where(u => u.Id == id)
             .Select(u => new UserDto(
                 u.Id,
                 u.FirstName,
                 u.LastName,
                 u.Email.Value,
                 u.Phone.Value))
             .FirstOrDefaultAsync(cancellationToken);
    }
}
