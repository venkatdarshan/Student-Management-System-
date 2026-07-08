using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using System.Text.RegularExpressions;
using webapidemo.Models;

namespace webapidemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly IConfiguration configuration;
        private readonly string connectionString;

        public LoginController(IConfiguration configuration)
        {
            this.configuration = configuration;
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        
        // REGISTER

        [HttpPost("Register")]
        public IActionResult Register(Login login)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(login.Username))
                {
                    return BadRequest("Username is required.");
                }

                if (string.IsNullOrWhiteSpace(login.Password))
                {
                    return BadRequest("Password is required.");
                }

                // Password must contain:
                // 8 characters
                // One uppercase
                // One lowercase
                // One number
                // One special character

                string pattern =
                @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&]).{8,}$";

                if (!Regex.IsMatch(login.Password, pattern))
                {
                    return BadRequest(
                        "Password must contain minimum 8 characters, one uppercase letter, one lowercase letter, one number and one special character."
                    );
                }

                using (MySqlConnection connection =
                       new MySqlConnection(connectionString))
                {
                    connection.Open();

                    // Check Username

                    string checkQuery =
                    "SELECT COUNT(*) FROM Users WHERE Username=@Username";

                    MySqlCommand checkCmd =
                    new MySqlCommand(checkQuery, connection);

                    checkCmd.Parameters.AddWithValue("@Username", login.Username.Trim());

                    int count =
                    Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (count > 0)
                    {
                        return BadRequest("Username already exists.");
                    }

                    // Insert User

                    string insertQuery =
                    @"INSERT INTO Users
            (Username,Password)
            VALUES
            (@Username,@Password)";

                    MySqlCommand cmd =
                    new MySqlCommand(insertQuery, connection);

                    cmd.Parameters.AddWithValue("@Username", login.Username.Trim());
                    cmd.Parameters.AddWithValue("@Password", login.Password);

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        return Ok("Registration Successful");
                    }

                    return BadRequest("Registration Failed");
                }
            }
            catch (MySqlException ex)
            {
                return StatusCode(500, "Database Error : " + ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error : " + ex.Message);
            }
        }

        // LOGIN
        // =========================

        [HttpPost]
        public IActionResult Login(Login login)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(login.Username) ||
                    string.IsNullOrWhiteSpace(login.Password))
                {
                    return BadRequest("Username and Password are required.");
                }

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"SELECT * FROM Users
                                     WHERE Username=@Username
                                     AND Password=@Password";

                    MySqlCommand cmd = new MySqlCommand(query, connection);

                    cmd.Parameters.AddWithValue("@Username", login.Username);
                    cmd.Parameters.AddWithValue("@Password", login.Password);

                    MySqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        reader.Close();
                        return Ok("Login Successful");
                    }

                    reader.Close();
                }

                return Unauthorized("Invalid Username or Password");
            }
            catch (MySqlException ex)
            {
                return StatusCode(500, "Database Error : " + ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error : " + ex.Message);
            }
        }
    }
}