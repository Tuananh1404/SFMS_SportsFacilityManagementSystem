using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using SFMSSolution.Application.Services.EmailTemplates;
using SFMSSolution.Domain.Entities;
using SFMSSolution.Domain.Enums;
using SFMSSolution.Infrastructure.Implements.UnitOfWorks;

namespace SFMSSolution.Application.ExternalService.Hangfire
{
    public class OwnerReminderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<OwnerReminderService> _logger;
        private readonly IEmailTemplateService _emailService;
        private readonly UserManager<User> _userManager;

        public OwnerReminderService(
            IUnitOfWork unitOfWork,
            ILogger<OwnerReminderService> logger,
            IEmailTemplateService emailService,
            UserManager<User> userManager)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _emailService = emailService;
            _userManager = userManager;
        }

        public async Task ExecuteAsync()
        {
            var now = DateTime.UtcNow;
            var pendingSlots = await _unitOfWork.SlotDetailRepository.GetAllPendingAsync();

            foreach (var slot in pendingSlots)
            {
                var slotStart = slot.Date.Date + slot.StartTime;
                var minutesUntilSlot = (slotStart - now).TotalMinutes;

                if (IsApproximately(minutesUntilSlot, 1440) || IsApproximately(minutesUntilSlot, 120))
                {
                    var facility = await _unitOfWork.FacilityRepository.GetFacilityBySlotIdAsync(slot.SlotId);
                    var owner = await _userManager.FindByIdAsync(facility.OwnerId.ToString());

                    if (owner != null && !string.IsNullOrEmpty(owner.Email))
                    {
                        string remindType = minutesUntilSlot > 130 ? "1 day" : "2 hours";

                        var placeholders = new Dictionary<string, string>
                        {
                            { "OwnerName", owner.FullName },
                            { "FacilityName", facility.Name },
                            { "BookingDate", slot.Date.ToString("dd/MM/yyyy") },
                            { "BookingTime", $"{slot.StartTime:hh\\:mm} - {slot.EndTime:hh\\:mm}" },
                            { "ReminderTime", remindType },
                            { "ManageLink", $"http://localhost:4200/shedule-owner/calendar" }
                        };

                        var sent = await _emailService.SendFromTemplateAsync(
                            "RemindOwnerConfirmBooking",
                            owner.Email,
                            placeholders
                        );

                        _logger.LogInformation($"📩 Đã gửi email nhắc nhở ({remindType}) đến {owner.Email}: {sent.Message}");
                    }
                }
            }
        }

        private bool IsApproximately(double actualMinutes, int targetMinutes, int tolerance = 5)
        {
            return Math.Abs(actualMinutes - targetMinutes) <= tolerance;
        }
    }
}
