using Models.Entities;

namespace Business.Repositories;

public interface IUserRepository : IRepositoryBase<User>
{
    Task<User?> GetByEmail(string email, CancellationToken ct = default);
    Task<List<User>> GetLecturers(CancellationToken ct = default);
    Task<List<User>> GetList(CancellationToken ct = default);
}
