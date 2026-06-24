using Microsoft.AspNetCore.Mvc;

namespace Greeting.Controllers
{
    [ApiController]
    [Route("api/End")]
    public class End_salutation : Controller
    {
        [HttpDelete]
        public string deleteEndSalutation()
        {
            return "bye bye ";
        }
    }
}}
