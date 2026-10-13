using Models;
using Models.Entities;
using Business.Repositories;

namespace Repository.Implementation;

public class LessonRepository : RepositoryBase<Lesson>, ILessonRepository
{
    public LessonRepository(AppDbContext db) : base(db) { }
}
