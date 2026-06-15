using Ajar_Waffer.Domain.Entities.NotificationModule;

namespace Ajar_Waffer.Services.SpecificationServices.NotificationSpecification
{
    public class UnreadNotificationsCountSpecification : BaseSpecification<UserNotification, int>
    {
        public UnreadNotificationsCountSpecification(string userId)
            : base(n => n.UserId == userId && !n.IsRead) { }
    }
}
