using CarolErpPublicWebApp.DTO.Request;
using CarolErpPublicWebApp.DTO.Response;
using CarolErpPublicWebApp.Contracts;
using CarolErpPublicWebApp.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using CarolErpPublicWebApp.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using CarolErpPublicWebApp.Dto.Request;

namespace MfaPublicApi.Controllers
{
    [Route("api/MfaApi")]
    [ApiController]
    //[AllowAnonymous]
    [EnableCors("MyPolicy")]
    public class CarolERPController : ControllerBase
    {
        ILoggerService _logger;
        IConfiguration _configuration;
        private readonly string APIUrl = string.Empty;
        public CarolERPController(ILoggerService logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
            APIUrl = _configuration["ApiUrl"];

        }

       

        [HttpPost("StatusByEmpCode", Name = "StatusByEmpCode")]

        public async Task<dynamic> StatusByEmpCode([FromBody] StatusReqDto statusReqDto)
        {

            ResDto _resDto = new ResDto();
            _logger.LogInfo("Calling API to StatusByEmpCode.");

            string APIUrl1 = APIUrl + "StatusByEmpCode";

            // Serialize the postReqDto to JSON
            string jsonData = JsonConvert.SerializeObject(statusReqDto);
            _logger.LogInfo($"Sending JSON data: {jsonData}");

            // Call the PostApi method and await the response
            var responseString = await Task.Run(() => APICalls.PostApiAsync(APIUrl1, jsonData));

            // Log the response for debugging
            _logger.LogInfo($"Response from API: {responseString}");

            _resDto.Result = responseString.Replace("\"", "");
            return Ok(JsonConvert.SerializeObject(_resDto));


        }
    }
}
