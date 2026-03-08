namespace Application.Interfaces
{
    public interface IActiveDirectoryService
    {
        List<string> GetEmailsByEmployeeNumbers(List<string> employeeNumbers);
        string GetEmployeeIdFromActiveDirectory(string username);
        bool IsEmployeeActiveActiveDirectory(string username);
    }
}
