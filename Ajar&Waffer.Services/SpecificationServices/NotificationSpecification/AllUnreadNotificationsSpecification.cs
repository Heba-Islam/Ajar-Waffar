using Ajar_Waffer.Domain.Entities.NotificationModule;

namespace Ajar_Waffer.Services.SpecificationServices.NotificationSpecification
{
    public class AllUnreadNotificationsSpecification : BaseSpecification<UserNotification, int>
    {
        public AllUnreadNotificationsSpecification(string userId)
            : base(n => n.UserId == userId && !n.IsRead) { }
    }
}
