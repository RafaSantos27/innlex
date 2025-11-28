using InnLex.Api.Notification;
using InnLex.Data;
using InnLex.Domain.Identity;

namespace InnLex.Api.Queries
{
    public abstract class BaseQueries
    {
        protected readonly ApplicationDbContext _context;
        protected readonly INotificator _notificator;
        protected readonly IAspNetUser _user;
        protected BaseQueries(ApplicationDbContext context, INotificator notificator, IAspNetUser user)
        {
            _context = context;
            _notificator = notificator;
            _user = user;
        }
    }
}
