using Models.Entities;

namespace Repository.Interfaces;

public interface IUserRepository : IRepositoryBase<User>
{
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    IQueryable<User> Query();
}
