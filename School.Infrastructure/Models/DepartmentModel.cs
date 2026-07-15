namespace School.Infrastructure.Models
{
    public class DepartmentModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Budget { get; set; }
        public List<CursoModel> Courses { get; set; } = new List<CursoModel>();
    }
}
