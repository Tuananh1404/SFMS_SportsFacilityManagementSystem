//using Microsoft.Extensions.Logging;
//using SFMSSolution.Domain.Enums;
//using SFMSSolution.Infrastructure.Implements.UnitOfWorks;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace SFMSSolution.Application.ExternalService.AutoCancel
//{
//    public class BookingAutoCancelJob
//    {
//        private readonly IUnitOfWork _unitOfWork;
//        private readonly ILogger<BookingAutoCancelJob> _logger;

//        public BookingAutoCancelJob(IUnitOfWork unitOfWork, ILogger<BookingAutoCancelJob> logger)
//        {
//            _unitOfWork = unitOfWork;
//            _logger = logger;
//        }

//        //public async Task ExecuteAsync()
//        //{
//        //    var now = DateTime.UtcNow;
//        //    var expiredTime = now.AddMinutes(-2);

//        //    // Lấy tất cả SlotDetail đang ở trạng thái Pending
//        //    var pendingSlots = await _unitOfWork.SlotDetailRepository.GetAllPendingAsync();

//        //    var affected = false;

//        //    foreach (var slot in pendingSlots)
//        //    {
//        //        if (slot.UpdatedDate <= expiredTime)
//        //        {
//        //            // ✅ Cập nhật slot về Available
//        //            slot.Status = SlotStatus.Available;
//        //            slot.UpdatedDate = now;
//        //            await _unitOfWork.SlotDetailRepository.UpdateAsync(slot);

//        //            // ✅ Tìm booking tương ứng (nếu có) để hủy
//        //            var booking = await _unitOfWork.BookingRepository
//        //                .GetBookingBySlotAndDateAndTimeAsync(slot.SlotId, slot.Date, slot.StartTime, slot.EndTime);

//        //            if (booking != null && booking.Status == BookingStatus.Pending)
//        //            {
//        //                booking.Status = BookingStatus.Canceled;
//        //                booking.UpdatedDate = now;
//        //                await _unitOfWork.BookingRepository.UpdateAsync(booking);
//        //                _logger.LogInformation($"[AUTO CANCEL] Booking {booking.Id} was canceled because the slot was pending too long.");
//        //            }

//        //            affected = true;
//        //        }
//        //    }

//        //    if (affected)
//        //    {
//        //        await _unitOfWork.CompleteAsync();
//        //    }
//        //}

//        public async Task ExecuteAsync()
//        {
//            var now = DateTime.UtcNow;

//            // Lấy tất cả SlotDetail đang ở trạng thái Pending
//            var pendingSlots = await _unitOfWork.SlotDetailRepository.GetAllPendingAsync();

//            var affected = false;

//            foreach (var slot in pendingSlots)
//            {
//                // Thời điểm bắt đầu slot (local slot time)
//                var slotStartDateTime = slot.Date.Date + slot.StartTime;

//                // Nếu còn dưới 1 giờ nữa mà slot vẫn Pending → Hủy
//                if (slotStartDateTime <= now.AddHours(1))
//                {
//                    // Đổi trạng thái slot về Available
//                    slot.Status = SlotStatus.Available;
//                    slot.UpdatedDate = now;
//                    await _unitOfWork.SlotDetailRepository.UpdateAsync(slot);

//                    // Hủy luôn booking nếu còn Pending
//                    var booking = await _unitOfWork.BookingRepository
//                        .GetBookingBySlotAndDateAndTimeAsync(slot.SlotId, slot.Date, slot.StartTime, slot.EndTime);

//                    if (booking != null && booking.Status == BookingStatus.Pending)
//                    {
//                        booking.Status = BookingStatus.Canceled;
//                        booking.UpdatedDate = now;
//                        await _unitOfWork.BookingRepository.UpdateAsync(booking);
//                        _logger.LogInformation($"[AUTO CANCEL] Booking {booking.Id} was canceled 1 hour before slot.");
//                    }

//                    affected = true;
//                }
//            }

//            if (affected)
//            {
//                await _unitOfWork.CompleteAsync();
//            }
//        }
//    }

//}


using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using SFMSSolution.Application.Services.EmailTemplates;
using SFMSSolution.Domain.Entities;
using SFMSSolution.Domain.Enums;
using SFMSSolution.Infrastructure.Implements.UnitOfWorks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SFMSSolution.Application.ExternalService.Hangfire
{
    public class BookingAutoCancelJob
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<BookingAutoCancelJob> _logger;
        private readonly UserManager<User> _userManager;
        private readonly IEmailTemplateService _emailService;

        public BookingAutoCancelJob(
            IUnitOfWork unitOfWork,
            ILogger<BookingAutoCancelJob> logger,
            UserManager<User> userManager,
            IEmailTemplateService emailService)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _userManager = userManager;
            _emailService = emailService;
        }

        public async Task ExecuteAsync()
        {
            var now = DateTime.UtcNow;
            var pendingSlots = await _unitOfWork.SlotDetailRepository.GetAllPendingAsync();
            var affected = false;

            foreach (var slot in pendingSlots)
            {
                var slotStart = slot.Date.Date + slot.StartTime;

                // Nếu còn dưới 1 tiếng mà vẫn pending thì hủy
                if (slotStart <= now.AddHours(1))
                {
                    // Cập nhật slot
                    slot.Status = SlotStatus.Available;
                    slot.UpdatedDate = now;
                    await _unitOfWork.SlotDetailRepository.UpdateAsync(slot);

                    // Tìm và cập nhật booking
                    var booking = await _unitOfWork.BookingRepository
                        .GetBookingBySlotAndDateAndTimeAsync(slot.SlotId, slot.Date, slot.StartTime, slot.EndTime);

                    if (booking != null && booking.Status == BookingStatus.Pending)
                    {
                        booking.Status = BookingStatus.Canceled;
                        booking.UpdatedDate = now;
                        await _unitOfWork.BookingRepository.UpdateAsync(booking);

                        // Gửi email thông báo cho khách hàng
                        var customer = await _userManager.FindByIdAsync(booking.UserId.ToString());
                        var facility = await _unitOfWork.FacilityRepository.GetFacilityBySlotIdAsync(slot.SlotId);

                        if (customer != null && !string.IsNullOrEmpty(customer.Email))
                        {
                            var placeholders = new Dictionary<string, string>
                            {
                                { "CustomerName", customer.FullName },
                                { "FacilityName", facility?.Name ?? "Sân thể thao" },
                                { "FacilityAddress", facility?.Address ?? "Chưa cập nhật" },
                                { "BookingDate", slot.Date.ToString("dd/MM/yyyy") },
                                { "BookingTime", $"{slot.StartTime:hh\\:mm} - {slot.EndTime:hh\\:mm}" },
                                { "Note", "Lịch của quý khách đã bị hủy." }
                            };

                            var sent = await _emailService.SendFromTemplateAsync(
                                "AutoCancelNotifyCustomer",
                                customer.Email,
                                placeholders
                            );

                            _logger.LogInformation($"📩 Email gửi đến {customer.Email}: {sent.Message}");
                        }

                        _logger.LogInformation($"[AUTO CANCEL] Booking {booking.Id} bị hủy vì slot chưa được xác nhận trước giờ.");
                    }

                    affected = true;
                }
            }

            if (affected)
            {
                await _unitOfWork.CompleteAsync();
            }
        }
    }
}
