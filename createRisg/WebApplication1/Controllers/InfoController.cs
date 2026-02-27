using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data.Odbc;
using System.Dynamic;

namespace createRisg.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class InfoController : ControllerBase
    {
        private static string _connectionString;
        public InfoController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("Sybase");
        }

        [HttpGet, Route("Sex")]
        public async Task<ActionResult> GetSex()
        {
            try
            {
                var data = new List<dynamic>();
                string query = "SELECT sex_id, sex FROM sys_member_sex where enabled = 1";
                using (OdbcConnection _connection = new OdbcConnection(_connectionString))
                {
                    using (OdbcCommand command = new OdbcCommand(query, _connection))
                    {
                        await _connection.OpenAsync();
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var row = new ExpandoObject() as IDictionary<string, object>;
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    row.Add(reader.GetName(i), reader[i]);
                                }
                                data.Add(row);
                            }
                        }
                        await _connection.CloseAsync();
                    }
                }
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet, Route("Location")]
        public async Task<ActionResult> GetLocation()
        {
            try
            {
                var data = new List<dynamic>();
                string query = "SELECT region_id, region, region_level, parent_region_id FROM sys_member_region where region_level = 1 ";
                using (OdbcConnection _connection = new OdbcConnection(_connectionString))
                {
                    using (OdbcCommand command = new OdbcCommand(query, _connection))
                    {
                        await _connection.OpenAsync();
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var row = new ExpandoObject() as IDictionary<string, object>;
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    row.Add(reader.GetName(i), reader[i]);
                                }
                                data.Add(row);
                            }
                        }
                        await _connection.CloseAsync();
                    }
                }
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet, Route("Site")]
        public async Task<ActionResult> GetSite(int parent_region_id)
        {
            try
            {
                var data = new List<dynamic>();
                string query = "SELECT region_id, region, region_level, parent_region_id FROM sys_member_region where parent_region_id = ?";
                using (OdbcConnection _connection = new OdbcConnection(_connectionString))
                {
                    using (OdbcCommand command = new OdbcCommand(query, _connection))
                    {
                        await _connection.OpenAsync();
                        command.Parameters.AddWithValue("@parent_region_id", parent_region_id);
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var row = new ExpandoObject() as IDictionary<string, object>;
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    row.Add(reader.GetName(i), reader[i]);
                                }
                                data.Add(row);
                            }
                        }
                        await _connection.CloseAsync();
                    }
                }
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet, Route("Region")]
        public async Task<ActionResult> GetRegion()
        {
            try
            {
                var data = new List<dynamic>();
                string query = "SELECT region_id, region, region_level, parent_region_id FROM sys_member_region where region_level = 9";
                using (OdbcConnection _connection = new OdbcConnection(_connectionString))
                {
                    using (OdbcCommand command = new OdbcCommand(query, _connection))
                    {
                        await _connection.OpenAsync();
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var row = new ExpandoObject() as IDictionary<string, object>;
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    row.Add(reader.GetName(i), reader[i]);
                                }
                                data.Add(row);
                            }
                        }
                        await _connection.CloseAsync();
                    }
                }
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet, Route("Country")]
        public async Task<ActionResult> GetCountry()
        {
            try
            {
                var data = new List<dynamic>();
                string query = "SELECT country_cname, country_prefix FROM sys_country_code where order_sequence > 0 and order_sequence < 4";
                using (OdbcConnection _connection = new OdbcConnection(_connectionString))
                {
                    using (OdbcCommand command = new OdbcCommand(query, _connection))
                    {
                        await _connection.OpenAsync();
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var row = new ExpandoObject() as IDictionary<string, object>;
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    row.Add(reader.GetName(i), reader[i]);
                                }
                                data.Add(row);
                            }
                        }
                        await _connection.CloseAsync();
                    }
                }
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet, Route("Shop")]
        public async Task<ActionResult> GetShop()
        {
            try
            {
                var data = new List<dynamic>();
                //string query = "SELECT Shopid, Sname FROM v_shop_alive_shop " +
                //    "where Reg_code NOT LIKE '%澳門%' AND Shopid != 'SHOP902' AND Shopid != 'SHOP226' AND Shopid !='SHOP925' " +
                //    "ORDER BY Shopid";  
                //string query = "SELECT Shopid, Sname FROM v_shop_alive " +
                //    "where Reg_code NOT LIKE '%澳門%' AND Shopid != 'SHOP902' AND Shopid != 'SHOP226' AND Shopid !='SHOP925' " +
                //    "ORDER BY Shopid";
                string query = "SELECT Shopid, Sname FROM v_shop_alive " +
                    "ORDER BY Shopid";
                using (OdbcConnection _connection = new OdbcConnection(_connectionString))
                {
                    using (OdbcCommand command = new OdbcCommand(query, _connection))
                    {
                        await _connection.OpenAsync();
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var row = new ExpandoObject() as IDictionary<string, object>;
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    row.Add(reader.GetName(i), reader[i]);
                                }
                                data.Add(row);
                            }
                        }
                        await _connection.CloseAsync();
                    }
                }
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet, Route("CountryPrefix")]
        public async Task<ActionResult> GetCountryPrefix(string country_prefix)
        {
            try
            {
                var data = new List<dynamic>();
                string query = "SELECT country_cname, country_prefix FROM sys_country_code where country_prefix = ?";
                using (OdbcConnection _connection = new OdbcConnection(_connectionString))
                {
                    using (OdbcCommand command = new OdbcCommand(query, _connection))
                    {
                        await _connection.OpenAsync();
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var row = new ExpandoObject() as IDictionary<string, object>;
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    row.Add(reader.GetName(i), reader[i]);
                                }
                                data.Add(row);
                            }
                        }
                        await _connection.CloseAsync();
                    }
                }
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet, Route("AgeRange")]
        public async Task<ActionResult> GetAgeRange()
        {
            try
            {
                var data = new List<dynamic>();
                string query = "SELECT age_range_id, age_range FROM sys_age_range where age_range_id != 0";
                using (OdbcConnection _connection = new OdbcConnection(_connectionString))
                {
                    using (OdbcCommand command = new OdbcCommand(query, _connection))
                    {
                        await _connection.OpenAsync();
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var row = new ExpandoObject() as IDictionary<string, object>;
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    row.Add(reader.GetName(i), reader[i]);
                                }
                                data.Add(row);
                            }
                        }
                        await _connection.CloseAsync();
                    }
                }
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet, Route("Type")]
        public async Task<ActionResult> GetType()
        {
            try
            {
                var data = new List<dynamic>();
                //string query = "SELECT mt_id, cname, prefix FROM sys_member_type WHERE prefix = 'V' or prefix = 'T'";
                string query = "SELECT mt_id, cname, prefix FROM sys_member_type WHERE prefix in ('C', 'V', 'T') order by cname";
                using (OdbcConnection _connection = new OdbcConnection(_connectionString))
                {
                    using (OdbcCommand command = new OdbcCommand(query, _connection))
                    {
                        await _connection.OpenAsync();
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var row = new ExpandoObject() as IDictionary<string, object>;
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    row.Add(reader.GetName(i), reader[i]);
                                }
                                data.Add(row);
                            }
                        }
                        await _connection.CloseAsync();
                    }
                }
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet, Route("Types")]
        public async Task<ActionResult> GetTypesAll()
        {
            try
            {
                var data = new List<dynamic>();
                string query = "SELECT mt_id, cname, prefix FROM sys_member_type";
                using (OdbcConnection _connection = new OdbcConnection(_connectionString))
                {
                    using (OdbcCommand command = new OdbcCommand(query, _connection))
                    {
                        await _connection.OpenAsync();
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var row = new ExpandoObject() as IDictionary<string, object>;
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    row.Add(reader.GetName(i), reader[i]);
                                }
                                data.Add(row);
                            }
                        }
                        await _connection.CloseAsync();
                    }
                }
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

        [HttpGet, Route("TypeById")]
        public async Task<ActionResult> GetTypeById(int mt_id)
        {
            try
            {
                var data = new List<dynamic>();
                string query = "SELECT mt_id, cname, prefix FROM sys_member_type where mt_id = ?";
                using (OdbcConnection _connection = new OdbcConnection(_connectionString))
                {
                    using (OdbcCommand command = new OdbcCommand(query, _connection))
                    {
                        await _connection.OpenAsync();
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var row = new ExpandoObject() as IDictionary<string, object>;
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    row.Add(reader.GetName(i), reader[i]);
                                }
                                data.Add(row);
                            }
                        }
                        await _connection.CloseAsync();
                    }
                }
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }

    }
}
