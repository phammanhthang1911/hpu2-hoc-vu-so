using Microsoft.EntityFrameworkCore;
using Models;
using Models.Entities;
using Repository.Interfaces;

namespace Repository.Implementation;

public class UserRepository : RepositoryBase<User>, IUserRepository
{
    public UserRepository(AppDbContext db) : base(db) { }

    public Task<User?> GetByEmailAsync(string email, CancellationToken ct = default) =>
        Db.Users.FirstOrDefaultAsync(x => x.Email == email, ct);

    public IQueryable<User> Query() => Db.Users.AsQueryable();
}
