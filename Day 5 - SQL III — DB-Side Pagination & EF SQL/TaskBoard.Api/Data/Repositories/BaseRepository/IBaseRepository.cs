namespace TaskBoard.Api.Repositories;

public interface IBaseRepository<TEntity, in TKey> where TEntity : class
{
    IQueryable<TEntity> GetQueryable();

    Task<TEntity?> GetById(TKey id, bool includeRelated = false);

    Task<List<TEntity>> GetAll(bool includeRelated = false);

    Task AddAsync(TEntity entity);

    Task AddRangeAsync(IEnumerable<TEntity> entities);

    void Update(TEntity entity);

    Task UpdateRangeAsync(IEnumerable<TEntity> entities);

    void Delete(TEntity entity);

    void DeleteRange(IEnumerable<TEntity> entities);

    Task<int> SaveChangesAsync();
}
