using Ajar_Waffer.Domain.Entities.NotificationModule;

namespace Ajar_Waffer.Services.SpecificationServices.NotificationSpecification
{
    public class UserNotificationsCountSpecification : BaseSpecification<UserNotification, int>
    {
        public UserNotificationsCountSpecification(string userId)
            : base(n => n.UserId == userId) { }
    }
}
