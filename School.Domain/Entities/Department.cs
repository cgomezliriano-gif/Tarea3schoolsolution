using School.Domain.Core;

namespace School.Domain.Entities
{
    public class Department : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public decimal Budget { get; set; }
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
