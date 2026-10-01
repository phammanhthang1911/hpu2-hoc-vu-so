using Models.Entities;

namespace Repository.Interfaces;

public interface ICourseRepository : IRepositoryBase<Course>
{
    IQueryable<Course> Query();
}

public interface ILessonRepository : IRepositoryBase<Lesson>
{
    IQueryable<Lesson> Query();
}
