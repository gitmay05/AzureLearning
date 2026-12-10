using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Microservice2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServiceBusReceiverController : ControllerBase
    {

        private readonly ServiceBusReceiverService _receiver;

        public ServiceBusReceiverController(ServiceBusReceiverService receiver)
        {
            _receiver = receiver;
        }

        [HttpPost("ReceiveSendUserData")]
        public async Task<IActionResult> ReceiveSendUserData()
        {
            //await _receiver.ExecuteAsync(CancellationToken token);
            return Ok("User Data Received");
        }
        // GET: api/<CompanyController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }


        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
