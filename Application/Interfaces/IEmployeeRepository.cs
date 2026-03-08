using Domain.Entites;

namespace Application.Interfaces
{
    public interface IEmployeeRepository
    {
        Employee? GetById(int id);
    }
}