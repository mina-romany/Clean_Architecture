using Application.Contracts;
using Application.Interfaces;
using Domain.Entites;
using Domain.Results;
using Microsoft.EntityFrameworkCore;

namespace Application.Implementations
{
    public sealed class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;

        public UserService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Response<string>> AssignClaimToUser(long userId, long claimId)
        {
            var claim = _unitOfWork.GenericRepository<Domain.Entites.Claim, long>().Get(x => x.Id == claimId);

            if (claim == null) 
            { 
                throw new Exception($"Invalid Claim Id {claimId}.");
            }

            var user = _unitOfWork.GenericRepository<User, long>().Get(x => x.Id == userId,
                                                              include: x => x.Include(x => x.UserClaims));

            if (user == null)
            {
                throw new Exception($"Invalid User Id {userId}.");
            }

            if (user.UserClaims is not null && user.UserClaims.Any(x => x.Claim.Id == claimId))
            {
                return Response<string>.Success("Claim Already Assined to the User");
            }

            var userClaim = new UserClaim
            {
                UserId = userId,
                ClaimId = claimId
            };

            await _unitOfWork.GenericRepository<UserClaim, long>().AddAsync(userClaim);
            await _unitOfWork.SaveAsync();

            return Response<string>.Success("Claim Assigned to the User Successfully");
        }

        public async Task<Response<string>> AssignRoleToUser(long userId, long roleId)
        {
            var role = _unitOfWork.GenericRepository<Role, long>().Get(x => x.Id == roleId);

            if (role == null)
            {
                throw new Exception($"Invalid Role Id {role}.");
            }

            var user = _unitOfWork.GenericRepository<User, long>().Get(x => x.Id == userId,
                                                              include: x => x.Include(x => x.UserRoles));

            if (user == null)
            {
                throw new Exception($"Invalid User Id {userId}.");
            }

            if (user.UserRoles is not null && user.UserRoles.Any(x => x.Role.Id == roleId))
            {
                return Response<string>.Success("Role Already Assined to the User");
            }

            var userRole = new UserRole
            {
                UserId = userId,
                RoleId = roleId
            };

            await _unitOfWork.GenericRepository<UserRole, long>().AddAsync(userRole);
            await _unitOfWork.SaveAsync();

            return Response<string>.Success("Role Assigned to the User Successfully");
        }

        public List<System.Security.Claims.Claim> GetUserClaims(int userId)
        {
            var user = _unitOfWork.GenericRepository<User, long>().Get(x => x.EmployeeNumber == userId, 
                                                              include: x => x.Include(x => x.UserRoles)
                                                                            .ThenInclude(x => x.Role)
                                                                            .ThenInclude(x => x.RoleClaims)
                                                                            .ThenInclude(x => x.Claim)
                                                                            .Include(x => x.UserClaims)
                                                                            .ThenInclude(x => x.Claim));
            if (user is null)
            { 
                throw new Exception($"User with EmployeeNumber {userId} not found.");
            }

            var claims = new List<System.Security.Claims.Claim>();

            if (user.UserRoles is not null && user.UserRoles.Any())
            {
                foreach (var userRole in user.UserRoles)
                {
                    if (userRole.Role is not null && userRole.Role.RoleClaims is not null)
                    {
                        foreach (var roleClaim in userRole.Role.RoleClaims)
                        {
                            if (roleClaim.Claim is not null)
                            {
                                claims.Add(new System.Security.Claims.Claim(roleClaim.Claim.Name, roleClaim.Claim.Value));
                            }
                        }
                    }
                }
            }

            if(user.UserClaims is not null && user.UserClaims.Any())
            {
                foreach (var userClaim in user.UserClaims)
                {
                    if (userClaim.Claim is not null)
                    {
                        claims.Add(new System.Security.Claims.Claim(userClaim.Claim.Name, userClaim.Claim.Value));
                    }
                }
            }

            return claims;
        }
    }
}