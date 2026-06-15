using Ajar_Waffer.Domain.Entities.NotificationModule;
using Ajar_Waffer.Domain.Interfaces;
using Ajar_Waffer.Services.SpecificationServices.NotificationSpecification;
using Ajar_Waffer.ServicesAbstraction;
using Ajar_Waffer.Shared.Notifications;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Ajar_Waffer.API.Pages.Admin.Notifications
{
    public class IndexModel : PageModel
    {
        private readonly INotificationService _notificationService;
        private readonly IUnitOfWork _unitOfWork;

        public IndexModel(INotificationService notificationService, IUnitOfWork unitOfWork)
        {
            _notificationService = notificationService;
            _unitOfWork = unitOfWork;
        }

        // ?? View Data ?????????????????????????????????????????????

        public List<UserNotification> Notifications { get; set; } = [];
        public bool SendSuccess { get; set; }
        public string? SendError { get; set; }

        // ?? Bound Form Properties ?????????????????????????????????

        [BindProperty] public string TargetType { get; set; } = "all";        // "all" | "specific"
        [BindProperty] public string? TargetUserId { get; set; }
        [BindProperty] public string NotificationType { get; set; } = "general";
        [BindProperty] public string Title { get; set; } = null!;
        [BindProperty] public string Body { get; set; } = null!;

        // ?? GET ???????????????????????????????????????????????????

        public async Task OnGetAsync()
        {
            await LoadNotificationsAsync();
        }

        // ?? POST: Send ????????????????????????????????????????????

        public async Task<IActionResult> OnPostSendAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadNotificationsAsync();
                SendError = "???? ?? ???????? ???????.";
                return Page();
            }

            try
            {
                var payload = new NotificationPayload(
                    Title: Title,
                    Body: Body,
                    Type: NotificationType,
                    SubType: "admin",
                    EntityId: null);

                if (TargetType == "specific" && !string.IsNullOrWhiteSpace(TargetUserId))
                {
                    await _notificationService.SendToUserAsync(TargetUserId.Trim(), payload);
                }
                else
                {
                    // ????? ??? ?????????? ???????
                    var allUserIds = await GetAllActiveUserIdsAsync();
                    await _notificationService.SendToUsersAsync(allUserIds, payload);
                }

                SendSuccess = true;
            }
            catch (Exception ex)
            {
                SendError = $"??? ??? ????? ???????: {ex.Message}";
            }

            await LoadNotificationsAsync();
            return Page();
        }

        // ?? Helpers ???????????????????????????????????????????????

        private async Task LoadNotificationsAsync()
        {
            // ??? ??? 50 ????? ????? ????????
            var all = await _unitOfWork
                .GetRepository<UserNotification, int>()
                .GetAllAsync(new RecentNotificationsSpecification(50));

            Notifications = all.OrderByDescending(n => n.CreatedAt).ToList();
        }

        private async Task<IEnumerable<string>> GetAllActiveUserIdsAsync()
        {
            var devices = await _unitOfWork
                .GetRepository<UserDevice, int>()
                .GetAllAsync(new AllActiveDevicesSpecification());

            return devices
                .Select(d => d.UserId)
                .Distinct()
                .ToList();
        }
    }
}
