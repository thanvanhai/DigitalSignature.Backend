// ============================================
// 1. IGenericRepository.cs
// Path: Domain/Interfaces/Repositories/
// ============================================
using DigitalSignature.Domain.Entities.Base;
using System.Linq.Expressions;

namespace DigitalSignature.Domain.Interfaces.Repositories;

public interface IGenericRepository<T> where T : BaseEntity
{
    // Query
    Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<T>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);

    // Command
    Task<T> AddAsync(T entity, CancellationToken cancellationToken = default);
    Task<List<T>> AddRangeAsync(List<T> entities, CancellationToken cancellationToken = default);
    Task UpdateAsync(T entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(T entity, CancellationToken cancellationToken = default);
    Task DeleteRangeAsync(List<T> entities, CancellationToken cancellationToken = default);

    // Count
    Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken cancellationToken = default);
    Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);
}