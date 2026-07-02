using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using webapidemo.Models;

namespace webapidemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnrollmentController : ControllerBase
    {
        IConfiguration _configuration;
        MySqlConnection _connection;

        public EnrollmentController(IConfiguration configuration)
        {
            _configuration = configuration;
            var constr = _configuration.GetConnectionString("DefaultConnection");

            _connection = new MySqlConnection(constr);
            _connection.Open();
        }

        // GET ALL
        [HttpGet]
        public IActionResult GetEnrollments()
        {
            try
            {
                string query = "SELECT * FROM enrollments";

                MySqlCommand cmd = new MySqlCommand(query, _connection);
                MySqlDataReader reader = cmd.ExecuteReader();

                List<Enrollment> enrollments = new List<Enrollment>();

                while (reader.Read())
                {
                    enrollments.Add(new Enrollment
                    {
                        EnrollmentId = reader.GetInt32("EnrollmentId"),
                        StudentId = reader.GetInt32("StudentId"),
                        CourseId = reader.GetInt32("CourseId"),
                        EnrollmentDate = DateOnly.FromDateTime(reader.GetDateTime("EnrollmentDate"))
                    });
                }

                reader.Close();
                return Ok(enrollments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // GET BY ID
        [HttpGet("{id}")]
        public IActionResult GetEnrollmentById(int id)
        {
            try
            {
                string query = "SELECT * FROM enrollments WHERE EnrollmentId=@id";

                MySqlCommand cmd = new MySqlCommand(query, _connection);
                cmd.Parameters.AddWithValue("@id", id);

                MySqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    Enrollment enrollment = new Enrollment
                    {
                        EnrollmentId = reader.GetInt32("EnrollmentId"),
                        StudentId = reader.GetInt32("StudentId"),
                        CourseId = reader.GetInt32("CourseId"),
                        EnrollmentDate = DateOnly.FromDateTime(reader.GetDateTime("EnrollmentDate"))
                    };

                    reader.Close();
                    return Ok(enrollment);
                }

                reader.Close();
                return NotFound("Enrollment Not Found");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // INSERT
        [HttpPost]
        public IActionResult AddEnrollment(Enrollment enrollment)
        {
            try
            {
                string query = @"INSERT INTO enrollments
                                (EnrollmentId, StudentId, CourseId, EnrollmentDate)
                                VALUES
                                (@EnrollmentId,@StudentId,@CourseId,@EnrollmentDate)";

                MySqlCommand cmd = new MySqlCommand(query, _connection);

                cmd.Parameters.AddWithValue("@EnrollmentId", enrollment.EnrollmentId);
                cmd.Parameters.AddWithValue("@StudentId", enrollment.StudentId);
                cmd.Parameters.AddWithValue("@CourseId", enrollment.CourseId);
                cmd.Parameters.AddWithValue("@EnrollmentDate",
                    enrollment.EnrollmentDate.ToString("yyyy-MM-dd"));

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    return Ok("Enrollment Added Successfully");
                }

                return BadRequest("Unable to Add Enrollment");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // UPDATE
        [HttpPut("{id}")]
        public IActionResult UpdateEnrollment(int id, Enrollment enrollment)
        {
            try
            {
                string query = @"UPDATE enrollments
                                 SET StudentId=@StudentId,
                                     CourseId=@CourseId,
                                     EnrollmentDate=@EnrollmentDate
                                 WHERE EnrollmentId=@id";

                MySqlCommand cmd = new MySqlCommand(query, _connection);

                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@StudentId", enrollment.StudentId);
                cmd.Parameters.AddWithValue("@CourseId", enrollment.CourseId);
                cmd.Parameters.AddWithValue("@EnrollmentDate",
                    enrollment.EnrollmentDate.ToString("yyyy-MM-dd"));

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    return Ok("Enrollment Updated Successfully");
                }

                return NotFound("Enrollment Not Found");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // DELETE
        [HttpDelete("{id}")]
        public IActionResult DeleteEnrollment(int id)
        {
            try
            {
                string query = "DELETE FROM enrollments WHERE EnrollmentId=@id";

                MySqlCommand cmd = new MySqlCommand(query, _connection);
                cmd.Parameters.AddWithValue("@id", id);

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    return Ok("Enrollment Deleted Successfully");
                }

                return NotFound("Enrollment Not Found");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}