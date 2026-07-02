namespace webapidemo.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public Student()
        {

        }
        public Student(int Id, string StudentName, string Department)
        {
            this.Id = Id;
            this.StudentName = StudentName;
            this.Department = Department;
        }
    }
}
