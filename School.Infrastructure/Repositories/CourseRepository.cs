using Microsoft.EntityFrameworkCore;
using School.Domain.Entities;
using School.Infrastructure.Context;
using School.Infrastructure.Core;
using School.Infrastructure.Exceptions;
using School.Infrastructure.Interfaces;

namespace School.Infrastructure.Repositories
{
    public class CourseRepository : BaseRepository<Course>, ICourseRepository
    {
        public CourseRepository(SchoolContext context) : base(context)
        {
        }

        public override async Task<IEnumerable<Course>> GetAllAsync()
        {
            return await _dbSet
                .Include(c => c.Department)
                .ToListAsync();
        }

        public override async Task<Course?> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(c => c.Department)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public override async Task AddAsync(Course course)
        {
            var exists = await _dbSet.AnyAsync(c => c.Name == course.Name);
            if (exists)
                throw CourseException.AlreadyExists(course.Name);

            await base.AddAsync(course);
        }

        public override async Task UpdateAsync(Course course)
        {
            var exists = await ExistsAsync(course.Id);
            if (!exists)
                throw CourseException.NotFound(course.Id);

            await base.UpdateAsync(course);
        }

        public override async Task DeleteAsync(int id)
        {
            var exists = await ExistsAsync(id);
            if (!exists)
                throw CourseException.NotFound(id);

            await base.DeleteAsync(id);
        }

        public async Task<IEnumerable<Course>> GetByDepartmentIdAsync(int departmentId)
        {
            return await _dbSet
                .Where(c => c.DepartmentId == departmentId)
                .Include(c => c.Department)
                .ToListAsync();
        }
    }
}
