using Microsoft.Extensions.Logging;
using SFMSSolution.Domain.Enums;
using SFMSSolution.Infrastructure.Implements.UnitOfWorks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SFMSSolution.Application.ExternalService.Hangfire
{
    public class BookingAutoConfirmJob
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<BookingAutoConfirmJob> _logger;

        public BookingAutoConfirmJob(IUnitOfWork unitOfWork, ILogger<BookingAutoConfirmJob> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task ExecuteAsync()
        {
            var now = DateTime.UtcNow;
            var thresholdTime = now.AddHours(1);

            var bookings = await _unitOfWork.BookingRepository.GetAllAsync();

            var toAutoConfirm = bookings.Where(b =>
                b.Status == BookingStatus.Pending &&
                b.StartTime.HasValue &&
                b.EndTime.HasValue &&
                b.BookingDate.Add(b.StartTime.Value) <= thresholdTime &&
                !(b.Note?.Contains("[OWNER_REJECTED]") ?? false)
            ).ToList();

            foreach (var booking in toAutoConfirm)
            {
                var slotDetail = await _unitOfWork.SlotDetailRepository
                    .GetBySlotAndTimeAsync(
                        booking.FacilityTimeSlotId,
                        booking.BookingDate,
                        booking.StartTime!.Value,
                        booking.EndTime!.Value
                    );

                if (slotDetail != null && slotDetail.Status == SlotStatus.Pending)
                {
                    booking.Status = BookingStatus.Completed;
                    booking.UpdatedDate = DateTime.UtcNow;

                    slotDetail.Status = SlotStatus.Booked;
                    slotDetail.UpdatedDate = DateTime.UtcNow;

                    await _unitOfWork.BookingRepository.UpdateAsync(booking);
                    await _unitOfWork.SlotDetailRepository.UpdateAsync(slotDetail);

                    _logger.LogInformation($"Booking {booking.Id} was auto-confirmed.");
                }
            }

            if (toAutoConfirm.Any())
            {
                await _unitOfWork.CompleteAsync();
            }
        }
    }
}
