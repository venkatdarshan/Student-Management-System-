using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using webapidemo.Models;
using WebApiDemo.Models;

namespace webapidemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        IConfiguration _configuration;
        MySqlConnection _connection;

        public CourseController(IConfiguration configuration)
        {
            _configuration = configuration;
            var constr = _configuration.GetConnectionString("DefaultConnection");

            _connection = new MySqlConnection(constr);
            _connection.Open();
        }

        // GET ALL
        [HttpGet]
        public IActionResult GetCourses()
        {
            try
            {
                string query = "SELECT * FROM courses";

                MySqlCommand cmd = new MySqlCommand(query, _connection);
                MySqlDataReader reader = cmd.ExecuteReader();

                List<Course> courses = new List<Course>();

                while (reader.Read())
                {
                    courses.Add(new Course
                    {
                        CourseId = reader.GetInt32("CourseId"),
                        CourseName = reader.GetString("CourseName"),
                        Credits = reader.GetInt32("Credits")
                    });
                }

                reader.Close();
                return Ok(courses);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // GET BY ID
        [HttpGet("{id}")]
        public IActionResult GetCourseById(int id)
        {
            try
            {
                string query = "SELECT * FROM courses WHERE CourseId=@id";

                MySqlCommand cmd = new MySqlCommand(query, _connection);
                cmd.Parameters.AddWithValue("@id", id);

                MySqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    Course course = new Course
                    {
                        CourseId = Convert.ToInt32(reader["CourseId"]),
                        CourseName = reader["CourseName"].ToString(),
                        Credits = Convert.ToInt32(reader["Credits"])
                    };

                    reader.Close();
                    return Ok(course);
                }

                reader.Close();
                return NotFound("Course Not Found");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // INSERT
        [HttpPost]
        public IActionResult AddCourse(Course course)
        {
            try
            {
                string query = @"INSERT INTO courses
                                (CourseId, CourseName, Credits)
                                VALUES
                                (@id, @name, @credits)";

                MySqlCommand cmd = new MySqlCommand(query, _connection);

                cmd.Parameters.AddWithValue("@id", course.CourseId);
                cmd.Parameters.AddWithValue("@name", course.CourseName);
                cmd.Parameters.AddWithValue("@credits", course.Credits);

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    return Ok("Course Added Successfully");
                }

                return BadRequest("Unable to Add Course");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // UPDATE
        [HttpPut("{id}")]
        public IActionResult UpdateCourse(int id, Course course)
        {
            try
            {
                string query = @"UPDATE courses
                                 SET CourseName=@name,
                                     Credits=@credits
                                 WHERE CourseId=@id";

                MySqlCommand cmd = new MySqlCommand(query, _connection);

                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@name", course.CourseName);
                cmd.Parameters.AddWithValue("@credits", course.Credits);

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    return Ok("Course Updated Successfully");
                }

                return NotFound("Course Not Found");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // DELETE
        [HttpDelete("{id}")]
        public IActionResult DeleteCourse(int id)
        {
            try
            {
                string query = "DELETE FROM courses WHERE CourseId=@id";

                MySqlCommand cmd = new MySqlCommand(query, _connection);
                cmd.Parameters.AddWithValue("@id", id);

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    return Ok("Course Deleted Successfully");
                }

                return NotFound("Course Not Found");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}