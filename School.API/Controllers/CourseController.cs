using Microsoft.AspNetCore.Mvc;
using School.Infrastructure.Exceptions;
using School.Infrastructure.Interfaces;
using School.Infrastructure.Models;
using School.Domain.Entities;

namespace School.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CourseController : ControllerBase
    {
        private readonly ICourseRepository _courseRepository;

        public CourseController(ICourseRepository courseRepository)
        {
            _courseRepository = courseRepository;
        }

        // GET: api/Course
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var courses = await _courseRepository.GetAllAsync();
            var models = courses.Select(c => new CursoModel
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                Credits = c.Credits,
                DepartmentId = c.DepartmentId,
                DepartmentName = c.Department?.Name
            });
            return Ok(models);
        }

        // GET: api/Course/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var course = await _courseRepository.GetByIdAsync(id);
            if (course == null)
                return NotFound($"Course with Id {id} was not found.");

            var model = new CursoModel
            {
                Id = course.Id,
                Name = course.Name,
                Description = course.Description,
                Credits = course.Credits,
                DepartmentId = course.DepartmentId,
                DepartmentName = course.Department?.Name
            };
            return Ok(model);
        }

        // GET: api/Course/department/3
        [HttpGet("department/{departmentId}")]
        public async Task<IActionResult> GetByDepartment(int departmentId)
        {
            var courses = await _courseRepository.GetByDepartmentIdAsync(departmentId);
            var models = courses.Select(c => new CursoModel
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                Credits = c.Credits,
                DepartmentId = c.DepartmentId,
                DepartmentName = c.Department?.Name
            });
            return Ok(models);
        }

        // POST: api/Course
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CursoModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var course = new Course
                {
                    Name = model.Name,
                    Description = model.Description,
                    Credits = model.Credits,
                    DepartmentId = model.DepartmentId
                };

                await _courseRepository.AddAsync(course);
                return CreatedAtAction(nameof(GetById), new { id = course.Id }, model);
            }
            catch (CourseException ex)
            {
                return Conflict(ex.Message);
            }
        }

        // PUT: api/Course/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CursoModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var course = new Course
                {
                    Id = id,
                    Name = model.Name,
                    Description = model.Description,
                    Credits = model.Credits,
                    DepartmentId = model.DepartmentId
                };

                await _courseRepository.UpdateAsync(course);
                return NoContent();
            }
            catch (CourseException ex)
            {
                return NotFound(ex.Message);
            }
        }

        // DELETE: api/Course/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _courseRepository.DeleteAsync(id);
                return NoContent();
            }
            catch (CourseException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
