using System.Linq.Expressions;

namespace KulupYonetimSistemi.Repositories
{
    public interface IRepository<T> where T : class
    {
        Task<List<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);
        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);

        // Şartlı sorgular için (LINQ desteği)
        IQueryable<T> Where(Expression<Func<T, bool>> expression);
    }
}