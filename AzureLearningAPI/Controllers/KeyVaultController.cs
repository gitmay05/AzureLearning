using Microsoft.AspNetCore.Mvc;

namespace AzureLearningAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class KeyVaultController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public KeyVaultController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // GET: api/KeyVaultTest/secrets
        [HttpGet("secrets")]
        public IActionResult GetSecrets()
        {
            var serviceBus = _configuration["ServiceBus:ServiceBusConnectionString"];
            var blobConn = _configuration["AzureBlob:ConnectionString"];
            var dummyApiKey = _configuration["ApiKeys:Dummy"];

            return Ok(new
            {
                ServiceBusConnectionString = MaskValue(serviceBus),
                AzureBlobConnectionString = MaskValue(blobConn),
                DummyApiKey = dummyApiKey
            });
        }

        private static string? MaskValue(string? value)
        {
            if (string.IsNullOrEmpty(value))
                return null;

            // Do not return full secret — mask the middle portion for safety
            if (value.Length <= 8)
                return "********";

            return value.Substring(0, 4) + "..." + value.Substring(value.Length - 4);
        }
    }
}
