using CarolErpPublicWebApp.Contracts;
using CarolErpPublicWebApp.DTO.Request;
using CarolErpPublicWebApp.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Linq;
using System.Threading.Tasks;

namespace CarolErpPublicWebApp.Controllers
{
    [Authorize]
    [Route("api/MfaApi")]
    [ApiController]
    [EnableCors("MyPolicy")]
    public class ExportOrderController : ControllerBase
    {
        private readonly ILoggerService _logger;
        private readonly IConfiguration _configuration;
        private readonly string _apiUrl;

        public ExportOrderController(
            ILoggerService logger,
            IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
            _apiUrl = _configuration["ApiUrl"];
        }

        private string GetBearerToken()
        {
            var authHeader = HttpContext.Request.Headers["Authorization"].FirstOrDefault();
            return authHeader?.StartsWith("Bearer ") == true
                ? authHeader.Substring("Bearer ".Length).Trim()
                : null;
        }

        [HttpPost("PostMfaCarolERPCtl")]
        public async Task<IActionResult> PostMfaCarolERPCtl([FromBody] ReqDto reqDto)
        {
            _logger.LogInfo("Calling API to post admin verification.");

            var token = GetBearerToken();
            string apiUrl = $"{_apiUrl}PostCarolERPCtl";
            string jsonData = JsonConvert.SerializeObject(reqDto);

            // Using the properly async HttpClient method
            var response = await APICalls.PostApiAsync(apiUrl, jsonData, token);

            _logger.LogInfo("Admin verification response received.");

            // Depending on what your API returns, you might want to return Content(response, "application/json") instead of Ok(response) if the response is already a JSON string.
            return Ok(response);
        }
    }
}