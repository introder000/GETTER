using GETTER.Application.Common;
using GETTER.Domain.Common;
using GETTER.Domain.Users;

namespace GETTER.Application.Users.DeleteUser;

public sealed class DeleteUserCommandHandler
{
    private readonly IUserWriteRepository _UserWriteRepository;
    private readonly IUnitOfWork _unitOfWork;
    public DeleteUserCommandHandler(IUserWriteRepository UserWriteRepository, IUnitOfWork unitOfWork)
    {
        _UserWriteRepository = UserWriteRepository;
        _unitOfWork = unitOfWork;
    }
    public async Task<Result<Guid>> Handle(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            User? User = await _UserWriteRepository.GetByIdAsync(id, cancellationToken);
            
            if (User is null)
                return Result<Guid>.Failure(UserErrors.UserNotFound);

            _UserWriteRepository.Remove(User);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(id);
        }
        catch(DomainException ex)
        {
            Result<Guid> res = Result<Guid>.Failure(ex.Error);
            return res;
        }
        
    }
}
