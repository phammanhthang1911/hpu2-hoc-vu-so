using Models.Entities;

namespace Business.Repositories;

public interface ICourseRepository : IRepositoryBase<Course>
{
    Task<List<Course>> GetList(string? keyword, bool publishedOnly, Guid? lecturerId, CancellationToken ct = default);
    Task<List<Course>> GetPublished(CancellationToken ct = default);
    Task<Course?> GetDetail(Guid id, CancellationToken ct = default);
    Task<Course?> GetByCode(string code, CancellationToken ct = default);
}
