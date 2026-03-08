using Domain.Results;
using System.Security.Claims;

namespace Application.Contracts
{
    public interface IUserService
    {
        List<Claim> GetUserClaims(int userId);
        Task<Response<string>> AssignRoleToUser(long userId, long roleId);
        Task<Response<string>> AssignClaimToUser(long userId, long claimId);
    }
}