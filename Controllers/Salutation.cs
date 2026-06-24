using Microsoft.AspNetCore.Mvc;

namespace practice.Controllers
{
    [Route("api/useless")]
    [ApiController]
    public class Salutation : ControllerBase
    {
        [HttpGet]
        public string getSalutation()
        {
            return "Welcome ";
        }
    }
}