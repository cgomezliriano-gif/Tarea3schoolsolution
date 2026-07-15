namespace School.Infrastructure.Exceptions
{
    public class DepartmentException : Exception
    {
        public DepartmentException(string message) : base(message)
        {
        }

        public DepartmentException(string message, Exception innerException) 
            : base(message, innerException)
        {
        }

        public static DepartmentException NotFound(int id) =>
            new DepartmentException($"Department with Id {id} was not found.");

        public static DepartmentException AlreadyExists(string name) =>
            new DepartmentException($"A department with the name '{name}' already exists.");
    }
}
