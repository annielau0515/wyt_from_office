using createRisg.Data;
using createRisg.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Converters;
using System.Data.Odbc;
using System.Diagnostics;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Transactions;
using createRisg.Dtos;
using System.Drawing;
using Microsoft.AspNetCore.Authorization;

namespace createRisg.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize(Policy = "AllowedUserPolicy")]
    public class AuthController : ControllerBase
    {
        private readonly ITokenRepo _TokenRepo;
        private readonly IContactRepo _ContactRepo;
        private readonly ILogger<ContactController> _logger;
        public AuthController(ITokenRepo tokenRepo, IContactRepo contactRepo, ILogger<ContactController> logger)
        {
            _TokenRepo = tokenRepo;
            _ContactRepo = contactRepo;
            _logger = logger;
        }

        [HttpGet("userinfo")]
        public IActionResult GetUserInfo()
        {
            var user = HttpContext.User;

            return Ok(new
            {
                Username = user.Identity?.Name,
                IsAuthenticated = user.Identity?.IsAuthenticated,
                AuthenticationType = user.Identity?.AuthenticationType,
                Claims = user.Claims.Select(c => new { c.Type, c.Value }).ToList()
            });
        }

        [HttpGet("check")]
        public IActionResult CheckAuth()
        {
            var user = HttpContext.User;

            if (User.Identity?.IsAuthenticated == true)
            {
                return Ok(new { authenticated = true, user.Identity?.Name });
            }
            return Unauthorized(new { message = "Windows Authentication required" }); // This triggers the browser auth dialog
        }
        [AllowAnonymous] // This endpoint doesn't require auth
        [HttpGet("status")]
        public IActionResult GetAuthStatus()
        {
            return Ok(new
            {
                Authenticated = User.Identity?.IsAuthenticated ?? false,
                Username = User.Identity?.Name,
                AuthenticationType = User.Identity?.AuthenticationType
            });
        }

        [HttpGet("/Auth/whoami")]
        public IActionResult WhoAmI()
        {
            return Ok(new
            {
                IsAuth = User.Identity?.IsAuthenticated ?? false,
                Name = User.Identity?.Name ?? "Anonymous"
            });
        }
    }
}
