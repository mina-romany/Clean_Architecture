using Domain.Results;

namespace Application.Contracts
{
    public interface IAuthService
    {
        Task<AuthResult> LoginAsync(string username);
    }
}