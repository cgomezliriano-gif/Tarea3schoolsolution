using Microsoft.AspNetCore.Mvc;
using School.Infrastructure.Exceptions;
using School.Infrastructure.Interfaces;
using School.Infrastructure.Models;
using School.Domain.Entities;

namespace School.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentRepository _departmentRepository;

        public DepartmentController(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        // GET: api/Department
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var departments = await _departmentRepository.GetAllAsync();
            var models = departments.Select(d => new DepartmentModel
            {
                Id = d.Id,
                Name = d.Name,
                Budget = d.Budget,
                Courses = d.Courses.Select(c => new CursoModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    Credits = c.Credits,
                    DepartmentId = c.DepartmentId
                }).ToList()
            });
            return Ok(models);
        }

        // GET: api/Department/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var department = await _departmentRepository.GetByIdWithCoursesAsync(id);
            if (department == null)
                return NotFound($"Department with Id {id} was not found.");

            var model = new DepartmentModel
            {
                Id = department.Id,
                Name = department.Name,
                Budget = department.Budget,
                Courses = department.Courses.Select(c => new CursoModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    Credits = c.Credits,
                    DepartmentId = c.DepartmentId
                }).ToList()
            };
            return Ok(model);
        }

        // POST: api/Department
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DepartmentModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var department = new Department
                {
                    Name = model.Name,
                    Budget = model.Budget
                };

                await _departmentRepository.AddAsync(department);
                return CreatedAtAction(nameof(GetById), new { id = department.Id }, model);
            }
            catch (DepartmentException ex)
            {
                return Conflict(ex.Message);
            }
        }

        // PUT: api/Department/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] DepartmentModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var department = new Department
                {
                    Id = id,
                    Name = model.Name,
                    Budget = model.Budget
                };

                await _departmentRepository.UpdateAsync(department);
                return NoContent();
            }
            catch (DepartmentException ex)
            {
                return NotFound(ex.Message);
            }
        }

        // DELETE: api/Department/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _departmentRepository.DeleteAsync(id);
                return NoContent();
            }
            catch (DepartmentException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
