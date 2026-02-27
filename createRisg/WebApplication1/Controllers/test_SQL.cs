using System.Data.Odbc;
using System.Data.SqlClient;
using AdoNetCore.AseClient;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace createRisg.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class sqlController : ControllerBase
    {
        //private readonly AseConnection _connection;

        //public RegionController(AseConnection connection)
        //{
        //    _connection = connection;
        //}


        [HttpGet]
        public async Task<IActionResult> GetRegion()
        {
            var tests = new List<Model.test>();

            using (var _connection = new SqlConnection("Data Source=data-api-kd.wyt.local,6897;Initial Catalog=KD_DataStaging_Dev;User ID=wytuser;Password=fung.wroc.se"))
            using (var command = new SqlCommand("SELECT * FROM test", _connection))
            {
                await _connection.OpenAsync();
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        tests.Add(new Model.test
                        {
                            Name = reader.GetString(0),
                            Age = reader.GetInt32(1),

                        });
                    }
                }
                await _connection.CloseAsync();
            }

            return Ok(tests);
        }

        [HttpGet("test")]
        [Authorize] // This will require authentication
        public IActionResult TestAuth()
        {
            var user = HttpContext.User;
            return Ok(new
            {
                IsAuthenticated = user.Identity?.IsAuthenticated,
                Username = user.Identity?.Name,
                AuthenticationType = user.Identity?.AuthenticationType
            });
        }

        [HttpGet("public")]
        public IActionResult PublicEndpoint()
        {
            return Ok(new { Message = "This is a public endpoint" });
        }
        //[HttpPost]
        //public async Task<IActionResult> CreateCustomer(Customer customer)
        //{
        //    using (var connection = new AseConnection("Data Source=YourServerName;User ID=YourUsername;Password=YourPassword;"))
        //    using (var command = new AseCommand("INSERT INTO Customers (Name, Email) VALUES (@Name, @Email)", _connection))
        //    {
        //        command.Parameters.AddWithValue("@Name", customer.Name);
        //        command.Parameters.AddWithValue("@Email", customer.Email);

        //        await _connection.OpenAsync();
        //        int rowsAffected = await command.ExecuteNonQueryAsync();
        //        await _connection.CloseAsync();

        //        if (rowsAffected > 0)
        //        {
        //            return CreatedAtAction(nameof(GetCustomers), new { id = customer.Id }, customer);
        //        }
        //        else
        //        {
        //            return BadRequest("Failed to create customer.");
        //        }
        //    }
        //}
    }

    //public class Customer
    //{
    //    public int Id { get; set; }
    //    public string Name { get; set; }
    //    public string Email { get; set; }
    //}
}