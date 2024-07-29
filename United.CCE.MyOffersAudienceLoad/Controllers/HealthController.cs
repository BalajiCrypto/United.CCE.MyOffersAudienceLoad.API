using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace United.CCE.MyOffersAudienceLoad.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public OkResult Get()
        {
            return Ok();
        }
    }
}
