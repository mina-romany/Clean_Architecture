namespace Application.Interfaces
{
    public interface IUnitOfWork
    {
        IGenericRepository<T, TPrimaryKey> GenericRepository<T, TPrimaryKey>() where T : class;
        int Save();
        Task<int> SaveAsync();
    }
}