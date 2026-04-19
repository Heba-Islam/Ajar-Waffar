using Ajar_Waffer.Domain.Entities.NotificationModule;

namespace Ajar_Waffer.Services.SpecificationServices.NotificationSpecification
{
    public class UserNotificationsSpecification : BaseSpecification<UserNotification, int>
    {
        public UserNotificationsSpecification(string userId, int pageIndex, int pageSize)
            : base(n => n.UserId == userId)
        {
            AddOrderByDescending(n => n.CreatedAt);
            ApplyPaging(pageIndex, pageSize);
        }
    }
}
