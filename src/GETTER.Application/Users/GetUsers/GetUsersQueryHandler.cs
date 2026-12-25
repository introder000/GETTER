using GETTER.Application.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace GETTER.Application.Users.GetUsers
{
    public sealed class GetUsersQueryHandler
    {
        private readonly IUserReadRepository _UserReadRepository;
        public GetUsersQueryHandler(IUserReadRepository UserReadRepository) 
        {
            _UserReadRepository = UserReadRepository;
        }
        public async Task<Result<IReadOnlyList<UserDto>>> Handle(CancellationToken cancellationToken)
        {
            IReadOnlyList<UserDto>? Users = 
                await _UserReadRepository.GetAllAsync(cancellationToken);
            
            return Result<IReadOnlyList<UserDto>>.Success(Users);
        }
    }
}
 