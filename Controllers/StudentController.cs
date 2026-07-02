using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using webapidemo.Models;

namespace webapidemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        IConfiguration _configuration;
        MySqlConnection _connection;

        public StudentController(IConfiguration configuration)
        {
            _configuration = configuration;
            var constr = _configuration.GetConnectionString("DefaultConnection");
            _connection = new MySqlConnection(constr);
            _connection.Open();
        }

        // GET ALL
        [HttpGet]
        public IActionResult GetStudent()
        {
            try
            {
                string query = "SELECT * FROM students";

                MySqlCommand cmd = new MySqlCommand(query, _connection);
                MySqlDataReader reader = cmd.ExecuteReader();

                List<Student> students = new List<Student>();

                while (reader.Read())
                {
                    students.Add(new Student
                    {
                        Id = reader.GetInt32("Id"),
                        StudentName = reader.GetString("StudentName"),
                        Department = reader.GetString("Department")
                    });
                }

                reader.Close();
                return Ok(students);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // GET BY ID
        [HttpGet("{id}")]
        public IActionResult GetStudentById(int id)
        {
            try
            {
                string query = "SELECT * FROM students WHERE Id=@id";

                MySqlCommand cmd = new MySqlCommand(query, _connection);
                cmd.Parameters.AddWithValue("@id", id);

                MySqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    Student student = new Student
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        StudentName = reader["StudentName"].ToString(),
                        Department = reader["Department"].ToString()
                    };

                    reader.Close();
                    return Ok(student);
                }

                reader.Close();
                return NotFound("Student Not Found");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // INSERT
        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            try
            {
                string query = @"INSERT INTO students
                                (Id, StudentName, Department)
                                VALUES
                                (@id, @Name, @Dept)";

                MySqlCommand cmd = new MySqlCommand(query, _connection);

                cmd.Parameters.AddWithValue("@id", student.Id);
                cmd.Parameters.AddWithValue("@Name", student.StudentName);
                cmd.Parameters.AddWithValue("@Dept", student.Department);

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    return Ok("Student Added Successfully");
                }

                return BadRequest("Unable to Add Student");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // UPDATE
        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int id, Student student)
        {
            try
            {
                string query = @"UPDATE students
                                 SET StudentName=@Name,
                                     Department=@Dept
                                 WHERE Id=@id";

                MySqlCommand cmd = new MySqlCommand(query, _connection);

                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@Name", student.StudentName);
                cmd.Parameters.AddWithValue("@Dept", student.Department);

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    return Ok("Student Updated Successfully");
                }

                return NotFound("Student Not Found");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // DELETE
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            try
            {
                string query = "DELETE FROM students WHERE Id=@id";

                MySqlCommand cmd = new MySqlCommand(query, _connection);
                cmd.Parameters.AddWithValue("@id", id);

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    return Ok("Student Deleted Successfully");
                }

                return NotFound("Student Not Found");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}