using Microsoft.EntityFrameworkCore;
using Models;
using Models.Entities;
using Business.Repositories;

namespace Repository.Implementation;

public class UserRepository : RepositoryBase<User>, IUserRepository
{
    public UserRepository(AppDbContext db) : base(db) { }

    public Task<User?> GetByEmail(string email, CancellationToken ct = default) =>
        Db.Users.FirstOrDefaultAsync(x => x.Email == email, ct);

    public Task<List<User>> GetLecturers(CancellationToken ct = default) =>
        Db.Users.AsNoTracking()
            .Where(x => x.Role == Roles.Lecturer && x.Status == UserStatuses.Active)
            .OrderBy(x => x.DisplayName)
            .ToListAsync(ct);

    public Task<List<User>> GetList(CancellationToken ct = default) =>
        Db.Users.AsNoTracking()
            .OrderBy(x => x.Role)
            .ThenBy(x => x.DisplayName)
            .ToListAsync(ct);
}
