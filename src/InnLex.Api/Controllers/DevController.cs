using InnLex.Api.Notification;
using InnLex.Domain.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InnLex.Api.Controllers
{
    public class DevController : MainController
    {
        public DevController(
			INotificator notificador,
			IAspNetUser user) : base(notificador, user)
        {
        }

        [HttpGet("status")]
        [AllowAnonymous]
        public IActionResult Status()
        {
            return Ok("API está funcionando!");
        }
    }
}
