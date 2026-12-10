using Azure.Messaging.ServiceBus;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mail;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace AzureLearningAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {

        private readonly ILogger<TestController> _logger;
        private readonly IConfiguration _configuration;

        public TestController(ILogger<TestController> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }


        //https://webapi270420026-hzc6ffcseqaxebfg.centralindia-01.azurewebsites.net/api/Test
        // GET: api/<TestController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            List<string> emailList=new List<string>();
            emailList.Add("pmcsgoc@gmail.com");

            SendMail("hello", "string subject", "vseen.alerts@gmail.com",
              emailList);

            return new string[] { "value1", "value2" };
        }

        //https://webapi270420026-hzc6ffcseqaxebfg.centralindia-01.azurewebsites.net/api/Test/1
        // GET api/<TestController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // Reads the API key from configuration and uses it to protect this action.
        [HttpGet("secure-data")]
        public IActionResult GetSecureData([FromHeader(Name = "X-Api-Key")] string? requestApiKey)
        {
            // Read the secret from Key Vault-backed configuration using the ApiKeys:Dummy key.
            var configuredApiKey = _configuration["ApiKeys:Dummy"];

            // Reject the request when the secret is missing from Key Vault and configuration.
            if (string.IsNullOrWhiteSpace(configuredApiKey))
                return StatusCode(StatusCodes.Status500InternalServerError, "API key is not configured.");

            // Reject the request when the caller did not send an API key.
            if (string.IsNullOrWhiteSpace(requestApiKey))
                return Unauthorized("The X-Api-Key header is required.");

            // Convert both values to bytes for a timing-safe comparison.
            var configuredKeyBytes = Encoding.UTF8.GetBytes(configuredApiKey);
            var requestKeyBytes = Encoding.UTF8.GetBytes(requestApiKey);

            // Compare the supplied key with the Key Vault value without exposing the secret.
            var isValid = CryptographicOperations.FixedTimeEquals(configuredKeyBytes, requestKeyBytes);

            // Reject the request when the supplied API key does not match the stored secret.
            if (!isValid)
                return Unauthorized("The API key is invalid.");

            // Return protected data without returning the API key to the caller.
            return Ok(new { Message = "The API key was validated successfully." });
        }


        [HttpGet("error")]
        public IActionResult ThrowError()
        {
            _logger.LogError(new Exception("This is a test error for Application Insights"),"Error in GET /api/test");
            throw new Exception("This is a test error for Application Insights");
        }

        [NonAction]
        public static void SendMail(string body, string subject, string from, List<string> emailList, List<string> ccList = null, string attachmentFile = "")
        {
            try
            {


                //client = new SmtpClient
                //{
                //    Host = "smtp.gmail.com",
                //    Port = 587,
                //    EnableSsl = true,
                //    DeliveryMethod = SmtpDeliveryMethod.Network,
                //    UseDefaultCredentials = false,

                //    Credentials = new System.Net.NetworkCredential("vseen.alerts@gmail.com", "Vseen@1234")
                //};


                using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                {
                    smtp.EnableSsl = true;
                    smtp.Credentials = new NetworkCredential("vseen.alerts@gmail.com", "Vseen@1234");

                    MailMessage message = new MailMessage();
                    message.From = new MailAddress(from);
                    foreach (var to in emailList)
                    {
                        message.To.Add(to);
                    }
                    if (ccList != null)
                    {
                        foreach (var cc in ccList)
                        {
                            message.CC.Add(cc);
                        }
                    }
                    message.Subject = subject;
                    message.Body = body;
                    message.IsBodyHtml = true;

                    if (!string.IsNullOrEmpty(attachmentFile))
                    {
                        message.Attachments.Add(new Attachment(attachmentFile));
                    }

                    smtp.Send(message);
                    Console.WriteLine("Email sent successfully.");
                }
            }
            catch (Exception ex)

            {
                Console.WriteLine("Error sending email: " + ex.Message);
            }
        }
    }
}
