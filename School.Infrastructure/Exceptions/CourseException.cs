namespace School.Infrastructure.Exceptions
{
    public class CourseException : Exception
    {
        public CourseException(string message) : base(message)
        {
        }

        public CourseException(string message, Exception innerException) 
            : base(message, innerException)
        {
        }

        public static CourseException NotFound(int id) =>
            new CourseException($"Course with Id {id} was not found.");

        public static CourseException AlreadyExists(string name) =>
            new CourseException($"A course with the name '{name}' already exists.");
    }
}
