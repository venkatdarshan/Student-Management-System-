namespace WebApiDemo.Models
{
    public class Course
    {
        public int CourseId { get; set; }

        public string CourseName { get; set; }

        public int Credits { get; set; }

        public Course()
        {
        }

        public Course(int courseId, string courseName, int credits)
        {
            CourseId = courseId;
            CourseName = courseName;
            Credits = credits;
        }
    }
}
