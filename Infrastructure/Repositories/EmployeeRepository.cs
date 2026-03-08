using Application.Interfaces;
using Domain.Entites;
using Infrastructure.Data;

namespace Infrastructure.Repositories
{
    public sealed class EmployeeRepository : IEmployeeRepository
    {
        private readonly ApplicationDbContext _context;

        public EmployeeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public Employee? GetById(int id)
        {
            return _context.Employees.Where(x => x.Number == id).FirstOrDefault();
        }
    }
}
