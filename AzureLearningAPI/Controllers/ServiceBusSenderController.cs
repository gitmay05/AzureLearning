using Azure.Messaging.ServiceBus;
using AzureLearningAPI.Interface;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Threading.Tasks;

namespace AzureLearningAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServiceBusSenderController : ControllerBase
    {

        private readonly IBlobService _blobService;
        private readonly ServiceBusSenderService _sender;


        public ServiceBusSenderController(ServiceBusSenderService sender, IBlobService blobService)
        {
            _sender = sender;
            _blobService = blobService;
        }


        public List<User> users = new List<User>()
        {
        new User { Id = 1, Name = "Prince", Email = "prince@test.com" },
        new User { Id = 2, Name = "Rahul", Email = "rahul@test.com" }
        };

        // GET: api/user
        [HttpGet]
        [HttpPut]
        public IActionResult GetUsers()
        {
            return Ok(users);
        }

        [HttpPost("SendUserData")]
        public async Task<IActionResult> SendUserData()
        {
             await _sender.SendMessageAsync(users);
            return Ok(users);
        }


        [HttpPost("UploadUserImage")]
        public async Task<IActionResult> UploadUserImage(IFormFile file)
        {
            try
            {
                var imageUrl = await _blobService.UploadImageAsync(file);

                return Ok(new
                {
                    Message = "Upload successful",
                    Url = imageUrl
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }



    }
}
