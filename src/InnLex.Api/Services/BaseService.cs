using FluentValidation;
using FluentValidation.Results;
using InnLex.Api.Notification;
using InnLex.Data;
using InnLex.Domain.Models;

namespace InnLex.Api.Services
{
    public abstract class BaseService
    {
        protected readonly ApplicationDbContext _context;
        protected readonly INotificator _notificator;

        protected BaseService(ApplicationDbContext context, INotificator notificator)
        {
            _context = context;
            _notificator = notificator;
        }

        protected void Notify(ValidationResult validationResult)
        {
            foreach (var error in validationResult.Errors)
            {
                Notify(error.ErrorMessage);
            }
        }

        protected void Notify(string mensagem) => _notificator.AddNotification(mensagem);

        protected bool ExecuteValidation<TV, TE>(TV validation, TE entity) where TV : AbstractValidator<TE> where TE : Entity
        {
            var validator = validation.Validate(entity);

            if (validator.IsValid) return true;

            Notify(validator);

            return false;
        }

        protected bool ExecuteValidation(ValidationResult validator)
        {
            if (validator.IsValid) return true;

            Notify(validator);

            return false;
        }

        protected bool ExecuteValidation(bool condition, string error)
        {
            if (condition)
                Notify(error);

            return !condition;
        }
    }
}
