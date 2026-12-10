using Azure.Messaging.ServiceBus;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mail;
using System.Net;
using System.Text.Json;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace AzureLearningAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {

        private readonly ILogger<TestController> _logger;

        public TestController(ILogger<TestController> logger)
        {
            _logger = logger;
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


        [HttpGet("error")]
        public IActionResult ThrowError()
        {
            _logger.LogError(new Exception("This is a test error for Application Insights"),"Error in GET /api/test");
            throw new Exception("This is a test error for Application Insights");
        }

        // POST api/<TestController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<TestController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<TestController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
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
