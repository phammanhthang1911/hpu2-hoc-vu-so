using Models;
using Models.Entities;
using Repository.Interfaces;

namespace Repository.Implementation;

public class CourseRepository : RepositoryBase<Course>, ICourseRepository
{
    public CourseRepository(AppDbContext db) : base(db) { }
    public IQueryable<Course> Query() => Db.Courses.AsQueryable();
}

public class LessonRepository : RepositoryBase<Lesson>, ILessonRepository
{
    public LessonRepository(AppDbContext db) : base(db) { }
    public IQueryable<Lesson> Query() => Db.Lessons.AsQueryable();
}
