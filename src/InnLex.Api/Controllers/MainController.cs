using InnLex.Api.Notification;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using InnLex.Domain.Identity;

namespace InnLex.Api.Controllers
{
	[Authorize("Bearer")]
    [ApiController]
    [Route("api/[controller]")]
    public abstract class MainController : Controller
    {
        private readonly INotificator _notificador;
        public readonly IAspNetUser _user;

        protected MainController(INotificator notificador, IAspNetUser user)
        {
            _notificador = notificador;
            _user = user;
        }

        protected bool ValidOperation() => !_notificador.HasNotification();

        protected ActionResult CustomResponse(object? result = null)
        {
            if (ValidOperation())
            {
                return Ok(new
                {
                    success = true,
                    data = result
                });
            }

            return BadRequest(new
            {
                success = false,
                errors = _notificador.GetNotifications().Errors.Select(n => n.ErrorMessage)
            });
        }

        protected ActionResult CustomResponse(ModelStateDictionary modelState)
        {
            if (!modelState.IsValid) NotifyErrorInvalidModel(modelState);
            return CustomResponse();
        }

        protected void NotifyErrorInvalidModel(ModelStateDictionary modelState)
        {
            var errors = modelState.Values.SelectMany(e => e.Errors);
            foreach (var error in errors)
            {
                var errorMsg = error.Exception == null ? error.ErrorMessage : error.Exception.Message;
                NotifyError(errorMsg);
            }
        }

        protected void NotifyError(string message) => _notificador.AddNotification(message);
    }
}
