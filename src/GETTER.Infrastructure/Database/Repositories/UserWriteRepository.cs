using GETTER.Application.Users;
using GETTER.Domain.Common.ValueObjects;
using GETTER.Domain.Users;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace GETTER.Infrastructure.Database.Repositories;

internal sealed class UserWriteRepository : IUserWriteRepository
{
    private readonly AppDbContext _db;

    public UserWriteRepository(AppDbContext db)
    {
        _db = db;
    }
    public void Add(User User)
    {
        _db.Users.Add(User);
    }
    public void Remove(User User)
    {
        _db.Users.Remove(User);
    }
    public Task<bool> EmailExistsAsync(Email email, CancellationToken cancellationToken)
    {
        return _db.Users.AnyAsync(w => w.Email == email, cancellationToken);
    }

    public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return _db.Users.FirstOrDefaultAsync(w => w.Id == id, cancellationToken);
    }
}
