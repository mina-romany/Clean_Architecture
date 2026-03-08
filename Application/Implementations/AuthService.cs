using Application.Contracts;
using Application.Interfaces;
using Domain.Results;

namespace Application.Implementations
{
    public sealed class AuthService : IAuthService
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IActiveDirectoryService _activeDirectoryService;

        public AuthService(IEmployeeRepository employeeRepository, IActiveDirectoryService activeDirectoryService)
        {
            _employeeRepository = employeeRepository;
            _activeDirectoryService = activeDirectoryService;
        }

        public async Task<AuthResult> LoginAsync(string username)
        {
            var userId = _activeDirectoryService.GetEmployeeIdFromActiveDirectory(username);

            if (string.IsNullOrEmpty(userId))
            {
                return new AuthResult
                {
                    IsAuthenticated = false
                };
            }

            var emp = _employeeRepository.GetById(Convert.ToInt32(userId));

            if (emp == null)
            {
                return new AuthResult
                {
                    IsAuthenticated = false
                };
            }

            throw new NotImplementedException();
        }
    }
}