using Microsoft.EntityFrameworkCore;
using School.Domain.Entities;
using School.Infrastructure.Context;
using School.Infrastructure.Core;
using School.Infrastructure.Exceptions;
using School.Infrastructure.Interfaces;

namespace School.Infrastructure.Repositories
{
    public class DepartmentRepository : BaseRepository<Department>, IDepartmentRepository
    {
        public DepartmentRepository(SchoolContext context) : base(context)
        {
        }

        public override async Task<IEnumerable<Department>> GetAllAsync()
        {
            return await _dbSet
                .Include(d => d.Courses)
                .ToListAsync();
        }

        public override async Task AddAsync(Department department)
        {
            var exists = await _dbSet.AnyAsync(d => d.Name == department.Name);
            if (exists)
                throw DepartmentException.AlreadyExists(department.Name);

            await base.AddAsync(department);
        }

        public override async Task UpdateAsync(Department department)
        {
            var exists = await ExistsAsync(department.Id);
            if (!exists)
                throw DepartmentException.NotFound(department.Id);

            await base.UpdateAsync(department);
        }

        public override async Task DeleteAsync(int id)
        {
            var exists = await ExistsAsync(id);
            if (!exists)
                throw DepartmentException.NotFound(id);

            await base.DeleteAsync(id);
        }

        public async Task<Department?> GetByIdWithCoursesAsync(int id)
        {
            return await _dbSet
                .Include(d => d.Courses)
                .FirstOrDefaultAsync(d => d.Id == id);
        }
    }
}
