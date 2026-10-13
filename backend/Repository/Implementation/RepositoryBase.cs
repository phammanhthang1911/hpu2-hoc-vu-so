using Microsoft.EntityFrameworkCore;
using Models;
using Business.Repositories;

namespace Repository.Implementation;

public class RepositoryBase<T> : IRepositoryBase<T> where T : class
{
    protected readonly AppDbContext Db;

    protected RepositoryBase(AppDbContext db) => Db = db;

    public virtual async Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await Db.Set<T>().FindAsync([id], ct);

    public virtual async Task AddAsync(T entity, CancellationToken ct = default) =>
        await Db.Set<T>().AddAsync(entity, ct);

    public virtual void Update(T entity) => Db.Set<T>().Update(entity);

    public virtual void Remove(T entity) => Db.Set<T>().Remove(entity);

    public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        Db.SaveChangesAsync(ct);
}
