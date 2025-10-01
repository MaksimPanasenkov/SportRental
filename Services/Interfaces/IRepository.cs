using Microsoft.CodeAnalysis.CSharp.Syntax;
using SportRental.Models;

namespace SportRental.Services.Interfaces
{
    interface IRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(int id);
    }
}
