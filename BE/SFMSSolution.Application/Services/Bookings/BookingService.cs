using AutoMapper;
using Microsoft.AspNetCore.Identity;
using SFMSSolution.Application.DataTransferObjects.Booking;
using SFMSSolution.Application.DataTransferObjects.Booking.Request;
using SFMSSolution.Application.Services.EmailTemplates;
using SFMSSolution.Domain.Entities;
using SFMSSolution.Domain.Enums;
using SFMSSolution.Infrastructure.Implements.UnitOfWorks;
using SFMSSolution.Response;

namespace SFMSSolution.Application.Services.Bookings
{
    public class BookingService : IBookingService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;       
        private readonly UserManager<User> _userManager;
        private readonly IEmailTemplateService _emailTemplateService;

        public BookingService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            UserManager<User> userManager,
            IEmailTemplateService emailTemplateService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userManager = userManager;
            _emailTemplateService = emailTemplateService;
        }

        public async Task<(IEnumerable<BookingDto> Bookings, int TotalCount)> GetAllBookingsAsync(string? name, int pageNumber, int pageSize)
        {
            var (bookings, totalCount) = await _unitOfWork.BookingRepository.GetAllBookingsWithDetailsAsync(name, pageNumber, pageSize);

            var bookingDtos = bookings.Select(b => new BookingDto
            {
                Id = b.Id,
                FacilityId = b.FacilityId,
                FacilityName = b.Facility?.Name ?? "",
                FacilityAddress = b.Facility?.Address ?? "",
                BookingDate = b.BookingDate,
                StartTime = b.StartTime ?? TimeSpan.Zero,
                EndTime = b.EndTime ?? TimeSpan.Zero,
                FinalPrice = b.FinalPrice,
                OwnerFullName = b.Facility?.Owner?.FullName ?? "",
                OwnerPhone = b.Facility?.Owner?.Phone ?? "",
                Note = b.Note
            });

            return (bookingDtos, totalCount);
        }

        public async Task<ApiResponse<BookingDto>> GetBookingDetailAsync(Guid bookingId)
        {
            var booking = await _unitOfWork.BookingRepository.GetBookingByIdWithDetailsAsync(bookingId);
            if (booking == null)
                return new ApiResponse<BookingDto>("Booking not found.");

            var owner = await _userManager.FindByIdAsync(booking.Facility?.OwnerId.ToString() ?? "");

            var result = new BookingDto
            {
                Id = booking.Id,
                FacilityId = booking.FacilityId,
                FacilityName = booking.Facility?.Name ?? "",
                FacilityAddress = booking.Facility?.Address ?? "",
                OwnerFullName = owner?.FullName ?? "",
                OwnerEmail = owner?.Email ?? "",
                OwnerPhone = owner?.Phone ?? "",

                BookingDate = booking.BookingDate,
                StartTime = booking.StartTime ?? TimeSpan.Zero,
                EndTime = booking.EndTime ?? TimeSpan.Zero,
                FinalPrice = booking.FinalPrice,

                CustomerName = booking.CustomerName,
                CustomerEmail = booking.CustomerEmail,
                CustomerPhone = booking.CustomerPhone,

                Note = booking.Note,
                PayImageUrl = booking.ImageUrl,
                Status = booking.Status.ToString(),

                CreatedDate = booking.CreatedDate,
            };

            return new ApiResponse<BookingDto>(result);
        }

        public async Task<IEnumerable<BookingDto>> GetBookingsByUserAsync(Guid userId)
        {
            var bookings = await _unitOfWork.BookingRepository.GetBookingsByUserAsync(userId);
            var result = new List<BookingDto>();

            foreach (var booking in bookings)
            {
                var facility = booking.Facility;
                var owner = await _userManager.FindByIdAsync(facility.OwnerId.ToString());

                var dto = new BookingDto
                {
                    Id = booking.Id,
                    FacilityId = facility.Id,
                    FacilityName = facility.Name,
                    FacilityAddress = facility.Address,
                    FacilityImageUrl = facility.ImageUrl,

                    OwnerFullName = owner?.FullName ?? "",
                    OwnerEmail = owner?.Email ?? "",
                    OwnerPhone = owner?.Phone ?? "",

                    BookingDate = booking.BookingDate,
                    StartTime = booking.StartTime ?? booking.FacilityTimeSlot?.StartTime ?? TimeSpan.Zero,
                    EndTime = booking.EndTime ?? booking.FacilityTimeSlot?.EndTime ?? TimeSpan.Zero,
                    FinalPrice = booking.FinalPrice,

                    CustomerName = booking.CustomerName,
                    CustomerEmail = booking.CustomerEmail,
                    CustomerPhone = booking.CustomerPhone,

                    Note = booking.Note,
                    PayImageUrl = booking.ImageUrl,

                    Status = booking.Status.ToString(),

                    CreatedDate = booking.CreatedDate,
                };

                result.Add(dto);
            }

            return result;
        }

        public async Task<ApiResponse<string>> CreateBookingAsync(BookingCreateRequestDto request, Guid userId)
        {
            var isBooked = await _unitOfWork.BookingRepository
                .IsTimeSlotBooked(request.FacilityTimeSlotId, request.BookingDate, request.StartTime, request.EndTime);

            if (isBooked)
                return new ApiResponse<string>("Time slot is already booked.");

            var facility = await _unitOfWork.FacilityRepository.GetFacilityByIdAsync(request.FacilityId);
            if (facility == null)
                return new ApiResponse<string>("Facility not found.");

            var owner = await _userManager.FindByIdAsync(facility.OwnerId.ToString());
            if (owner == null || string.IsNullOrEmpty(owner.Email))
                return new ApiResponse<string>("Chủ sân không có email để gửi xác nhận.");

            var price = await _unitOfWork.FacilityPriceRepository.GetByTimeSlotIdAsync(request.FacilityTimeSlotId);

            var booking = new Booking
            {
                Id = Guid.NewGuid(),
                FacilityId = request.FacilityId,
                FacilityTimeSlotId = request.FacilityTimeSlotId,
                BookingDate = request.BookingDate.Date,
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                FinalPrice = price?.FinalPrice ?? request.FinalPrice,

                CustomerName = request.CustomerName,
                CustomerPhone = request.CustomerPhone,
                CustomerEmail = request.CustomerEmail,
                Note = request.Note,
                ImageUrl = request.PayImageUrl,
                Status = BookingStatus.Pending,
                UserId = userId,
                CreatedDate = DateTime.UtcNow
            };

            await _unitOfWork.BookingRepository.AddAsync(booking);

            // ✅ Kiểm tra SlotDetail đã tồn tại chưa
            var existingSlotDetail = await _unitOfWork.SlotDetailRepository
                .GetBySlotAndTimeAsync(request.FacilityTimeSlotId, request.BookingDate, request.StartTime, request.EndTime);

            if (existingSlotDetail != null &&
                (existingSlotDetail.Status == SlotStatus.Available ||
                 (existingSlotDetail.Note?.Contains("[OWNER_REJECTED]") ?? false)))
            {
                // ✅ Cập nhật lại slotDetail
                existingSlotDetail.Status = SlotStatus.Pending;
                existingSlotDetail.BasePrice = price?.BasePrice ?? 0;
                existingSlotDetail.Coefficient = price?.Coefficient ?? 1;
                existingSlotDetail.FinalPrice = booking.FinalPrice;
                existingSlotDetail.Deposit = booking.FinalPrice * 0.3m;
                existingSlotDetail.Note = null;
                existingSlotDetail.UpdatedDate = DateTime.UtcNow;

                await _unitOfWork.SlotDetailRepository.UpdateAsync(existingSlotDetail);
            }
            else if (existingSlotDetail == null)
            {
                var slotDetail = new SlotDetail
                {
                    Id = Guid.NewGuid(),
                    SlotId = request.FacilityTimeSlotId,
                    Date = request.BookingDate.Date,
                    StartTime = request.StartTime,
                    EndTime = request.EndTime,
                    Status = SlotStatus.Pending,
                    BasePrice = price?.BasePrice ?? 0,
                    Coefficient = price?.Coefficient ?? 1,
                    FinalPrice = booking.FinalPrice,
                    Deposit = booking.FinalPrice * 0.3m,
                    CreatedDate = DateTime.UtcNow,
                    UpdatedDate = DateTime.UtcNow
                };

                await _unitOfWork.SlotDetailRepository.AddAsync(slotDetail);
            }
            else
            {
                return new ApiResponse<string>("Thời gian đã có người đặt.");
            }

            await _unitOfWork.CompleteAsync();

            var placeholders = new Dictionary<string, string>
    {
        { "OwnerName", owner.FullName },
        { "CustomerName", request.CustomerName },
        { "CustomerPhone", request.CustomerPhone },
        { "CustomerEmail", request.CustomerEmail },
        { "FacilityName", facility.Name },
        { "FacilityAddress", facility.Address },
        { "BookingDate", booking.BookingDate.ToString("dd/MM/yyyy") },
        { "BookingTime", $"{booking.StartTime:hh\\:mm} - {booking.EndTime:hh\\:mm}" },
        { "Note", string.IsNullOrWhiteSpace(request.Note) ? "Không có ghi chú" : request.Note },
        { "Price", booking.FinalPrice.ToString("N0") + " VND" },
        { "PayUrl", string.IsNullOrEmpty(booking.ImageUrl) ? "" : booking.ImageUrl },
        { "ManageLink", $"http://localhost:4200/shedule-owner/book/{booking.Id}" }
    };

            var emailSent = await _emailTemplateService.SendFromTemplateAsync(
                "BookingRequestOwner", owner.Email, placeholders);

            if (!emailSent.Success)
            {
                return new ApiResponse<string>(false, $"Đặt sân thành công nhưng gửi email cho chủ sân thất bại: {emailSent.Message}");
            }

            var summary = $"Yêu cầu đặt sân đã được gửi: {facility.Name}, ngày {booking.BookingDate:dd/MM/yyyy}, " +
                          $"giờ {booking.StartTime:hh\\:mm} - {booking.EndTime:hh\\:mm}. Đang chờ chủ sân xác nhận.";

            return new ApiResponse<string>(true, summary);
        }



        // Cancelling Booking 
        public async Task<ApiResponse<string>> CancelBookingByCustomerAsync(
         Guid slotId,
         DateTime date,
         TimeSpan startTime,
         TimeSpan endTime,
         Guid userId)
        {
            // Lấy Booking theo thông tin slot và thời gian
            var booking = await _unitOfWork.BookingRepository
                .GetBookingBySlotAndDateAndTimeAsync(slotId, date, startTime, endTime);

            if (booking == null)
                return new ApiResponse<string>("Booking not found for this slot and time.");

            if (booking.UserId != userId)
                return new ApiResponse<string>("You are not authorized to cancel this booking.");

            if (booking.Status != BookingStatus.Pending)
                return new ApiResponse<string>("Only bookings in pending status can be canceled.");

            // Kiểm tra SlotDetail tương ứng
            var slotDetail = await _unitOfWork.SlotDetailRepository
                .GetBySlotAndTimeAsync(slotId, date, startTime, endTime);

            if (slotDetail == null || slotDetail.Status != SlotStatus.Pending)
                return new ApiResponse<string>("This slot is not in a cancellable state.");

            // Cập nhật trạng thái
            booking.Status = BookingStatus.Canceled;
            booking.UpdatedDate = DateTime.UtcNow;


            slotDetail.Status = SlotStatus.Available;
            slotDetail.UpdatedDate = DateTime.UtcNow;
            var price = await _unitOfWork.FacilityPriceRepository.GetByTimeSlotIdAsync(slotId);
            if (price != null)
            {
                slotDetail.BasePrice = price.BasePrice;
                slotDetail.Coefficient = price.Coefficient;
                slotDetail.FinalPrice = price.BasePrice * price.Coefficient;
                slotDetail.Deposit = slotDetail.FinalPrice * 0.3m;
            }

            await _unitOfWork.BookingRepository.UpdateAsync(booking);
            await _unitOfWork.SlotDetailRepository.UpdateAsync(slotDetail);
            await _unitOfWork.CompleteAsync();

            return new ApiResponse<string>(true, "Booking canceled successfully and slot is now available.");
        }


        public async Task<bool> UpdateBookingAsync(Guid id, BookingUpdateRequestDto request)
        {
            var booking = await _unitOfWork.BookingRepository.GetByIdAsync(id);
            if (booking == null)
                return false;

            booking.BookingDate = request.BookingDate;
            booking.Note = request.Note;
            booking.FacilityTimeSlotId = request.FacilityTimeSlotId;

            if (!string.IsNullOrWhiteSpace(request.Status) &&
                Enum.TryParse<BookingStatus>(request.Status, true, out var parsedStatus))
            {
                booking.Status = parsedStatus;
            }

            booking.UpdatedDate = DateTime.UtcNow;

            await _unitOfWork.BookingRepository.UpdateAsync(booking);
            await _unitOfWork.CompleteAsync();

            return true;
        }


        public async Task<bool> DeleteBookingAsync(Guid id)
        {
            await _unitOfWork.BookingRepository.DeleteAsync(id);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool> UpdateBookingStatusAsync(Guid bookingId, BookingStatusUpdateRequestDto request)
        {
            var booking = await _unitOfWork.BookingRepository.GetByIdAsync(bookingId);
            if (booking == null) return false;

            if (!Enum.TryParse<BookingStatus>(request.Status, true, out var status))
                throw new Exception("Invalid status value.");

            booking.Status = status;
            booking.UpdatedDate = DateTime.UtcNow;

            await _unitOfWork.BookingRepository.UpdateAsync(booking);
            await _unitOfWork.CompleteAsync();

            // Gửi thông báo qua SignalR và Email ở bước dưới
            return true;
        }


        // Calendar
        public async Task<ApiResponse<FacilityBookingCalendarDto>> GetCalendarForCustomerAsync(Guid facilityId, Guid? userId)
        {
            var facility = await _unitOfWork.FacilityRepository.GetFacilityByIdAsync(facilityId);
            if (facility == null)
                return new ApiResponse<FacilityBookingCalendarDto>("Facility not found.");

            var today = DateTime.Today.AddDays(-14);
            var futureDays = 35;
            var slotDuration = TimeSpan.FromMinutes(90);
            var endDate = today.AddDays(futureDays);

            var timeSlots = await _unitOfWork.FacilityTimeSlotRepository.GetByFacilityIdAsync(facilityId);
            var bookings = await _unitOfWork.BookingRepository.GetBookingsByFacilityAsync(facilityId, today, endDate);
            var slotDetails = await _unitOfWork.SlotDetailRepository.GetByFacilityIdAndDateRangeAsync(facilityId, today, endDate);
            var prices = await _unitOfWork.FacilityPriceRepository.GetAllByFacilityIdAsync(facilityId);

            var slotDetailMap = slotDetails.ToDictionary(
                d => (d.SlotId, d.Date, d.StartTime, d.EndTime), d => d);

            var priceMap = prices.ToDictionary(p => p.FacilityTimeSlotId, p => p);

            var calendarItems = new List<FacilityBookingSlotDto>();

            foreach (var slot in timeSlots)
            {
                for (int i = 0; i < futureDays; i++)
                {
                    var date = today.AddDays(i);
                    if (slot.StartDate > date || slot.EndDate < date) continue;

                    for (var time = slot.StartTime; time + slotDuration <= slot.EndTime; time += slotDuration)
                    {
                        var key = (slot.Id, date, time, time + slotDuration);
                        slotDetailMap.TryGetValue(key, out var slotDetail);
                        priceMap.TryGetValue(slot.Id, out var price);

                        var booking = bookings.FirstOrDefault(b =>
                            b.FacilityTimeSlotId == slot.Id &&
                            b.BookingDate.Date == date &&
                            b.StartTime == time &&
                            b.EndTime == time + slotDuration);

                        var status = SlotStatus.Available;

                        if (slotDetail != null)
                        {
                            if (slotDetail.Status == SlotStatus.Pending)
                            {
                                if (booking != null && userId.HasValue && booking.UserId == userId.Value)
                                    status = SlotStatus.Pending; // đúng khách đã book thì cho thấy Pending
                                else
                                    status = SlotStatus.Full;    // còn lại khách khác thì thấy Full
                            }
                            else
                            {
                                status = slotDetail.Status;
                            }
                        }
                        else if (booking != null)
                        {
                            if (booking.Status == BookingStatus.Pending)
                            {
                                if (userId.HasValue && booking.UserId == userId.Value)
                                    status = SlotStatus.Pending;
                                else
                                    status = SlotStatus.Full;
                            }
                            else if (booking.Status == BookingStatus.Confirmed)
                            {
                                status = SlotStatus.Full;
                            }
                        }


                        calendarItems.Add(new FacilityBookingSlotDto
                        {
                            SlotId = slot.Id,
                            StartTime = time,
                            EndTime = time + slotDuration,
                            StartDate = date,
                            EndDate = date,
                            Status = status,
                            Note = slotDetail?.Note ?? booking?.Note ?? "",
                            FinalPrice = slotDetail?.FinalPrice ?? price?.FinalPrice ?? 0,
                            UserId = booking?.UserId
                        });
                    }
                }
            }

            return new ApiResponse<FacilityBookingCalendarDto>(new FacilityBookingCalendarDto
            {
                FacilityId = facility.Id,
                Name = facility.Name,
                Address = facility.Address,
                Description = facility.Description,
                ImageUrl = facility.ImageUrl,
                Calendar = calendarItems
            });
        }




        public async Task<ApiResponse<FacilityBookingCalendarDto>> GetCalendarForGuestAsync(Guid facilityId)
        {
            var facility = await _unitOfWork.FacilityRepository.GetFacilityByIdAsync(facilityId);
            if (facility == null)
                return new ApiResponse<FacilityBookingCalendarDto>("Facility not found.");

            var today = DateTime.Today.AddDays(-14);
            var futureDays = 35;
            var endDate = today.AddDays(futureDays);
            var slotDuration = TimeSpan.FromMinutes(90);

            var slots = await _unitOfWork.FacilityTimeSlotRepository.GetByFacilityIdAsync(facilityId);
            var bookings = await _unitOfWork.BookingRepository
                .GetBookingsByFacilityAsync(facilityId, today, endDate);
            var slotDetails = await _unitOfWork.SlotDetailRepository
                .GetByFacilityIdAndDateRangeAsync(facilityId, today, endDate);
            var prices = await _unitOfWork.FacilityPriceRepository
                .GetAllByFacilityIdAsync(facilityId);

            var slotDetailDict = slotDetails.ToDictionary(x => (x.SlotId, x.Date, x.StartTime, x.EndTime));
            var priceDict = prices.ToDictionary(x => x.FacilityTimeSlotId);
            var bookingDict = bookings.ToDictionary(b => (b.FacilityTimeSlotId, b.BookingDate.Date, b.StartTime, b.EndTime));

            var calendarItems = new List<FacilityBookingSlotDto>();

            foreach (var slot in slots)
            {
                for (int i = 0; i < futureDays; i++)
                {
                    var date = today.AddDays(i);
                    if (slot.StartDate > date || slot.EndDate < date) continue;

                    for (var time = slot.StartTime; time + slotDuration <= slot.EndTime; time += slotDuration)
                    {
                        var subEnd = time + slotDuration;
                        var key = (slot.Id, date, time, subEnd);
                        slotDetailDict.TryGetValue(key, out var slotDetail);
                        bookingDict.TryGetValue(key, out var booking);
                        priceDict.TryGetValue(slot.Id, out var price);

                        var status = SlotStatus.Available;
                        if (slotDetail != null)
                        {
                            status = slotDetail.Status;
                        }
                        else if (booking != null)
                        {
                            if (booking.Status == BookingStatus.Pending || booking.Status == BookingStatus.Confirmed)
                                status = SlotStatus.Full;
                        }
                        else if (slot.Status == SlotStatus.Closed)
                        {
                            status = SlotStatus.Closed;
                        }

                        calendarItems.Add(new FacilityBookingSlotDto
                        {
                            SlotId = slot.Id,
                            StartTime = time,
                            EndTime = subEnd,
                            StartDate = date,
                            EndDate = date,
                            Status = status,
                            Note = slotDetail?.Note ?? booking?.Note ?? "",
                            FinalPrice = slotDetail?.FinalPrice ?? price?.FinalPrice ?? 0
                        });
                    }
                }
            }

            return new ApiResponse<FacilityBookingCalendarDto>(new FacilityBookingCalendarDto
            {
                FacilityId = facility.Id,
                Name = facility.Name,
                Address = facility.Address,
                Description = facility.Description,
                ImageUrl = facility.ImageUrl,
                Calendar = calendarItems
            });
        }


        public async Task<ApiResponse<FacilityBookingCalendarDto>> GetFacilityCalendarAsync(Guid facilityId, Guid? userId = null)
        {
            var facility = await _unitOfWork.FacilityRepository.GetFacilityByIdAsync(facilityId);
            if (facility == null)
                return new ApiResponse<FacilityBookingCalendarDto>("Facility not found.");

            var today = DateTime.Today.AddDays(-14);
            var futureDays = 35;
            var endDate = today.AddDays(futureDays);
            var slotDuration = TimeSpan.FromMinutes(90);

            var slots = await _unitOfWork.FacilityTimeSlotRepository.GetByFacilityIdAsync(facilityId);
            var bookings = await _unitOfWork.BookingRepository
                .GetBookingsByFacilityAsync(facilityId, today, endDate);
            var slotDetails = await _unitOfWork.SlotDetailRepository
                .GetByFacilityIdAndDateRangeAsync(facilityId, today, endDate);
            var prices = await _unitOfWork.FacilityPriceRepository
                .GetAllByFacilityIdAsync(facilityId);

            var slotDetailDict = slotDetails.ToDictionary(x => (x.SlotId, x.Date, x.StartTime, x.EndTime));
            var priceDict = prices.ToDictionary(x => x.FacilityTimeSlotId);
            var bookingDict = bookings.ToDictionary(b => (b.FacilityTimeSlotId, b.BookingDate.Date, b.StartTime, b.EndTime));

            var calendarItems = new List<FacilityBookingSlotDto>();

            foreach (var slot in slots)
            {
                for (int i = 0; i < futureDays; i++)
                {
                    var date = today.AddDays(i);
                    if (slot.StartDate > date || slot.EndDate < date) continue;

                    for (var time = slot.StartTime; time + slotDuration <= slot.EndTime; time += slotDuration)
                    {
                        var subEnd = time + slotDuration;
                        var key = (slot.Id, date, time, subEnd);
                        slotDetailDict.TryGetValue(key, out var slotDetail);
                        bookingDict.TryGetValue(key, out var booking);
                        priceDict.TryGetValue(slot.Id, out var price);

                        var status = SlotStatus.Available;

                        if (slotDetail != null)
                        {
                            status = slotDetail.Status;
                        }
                        else if (booking != null)
                        {
                            if (booking.Status == BookingStatus.Pending)
                                status = SlotStatus.Pending;
                            else if (userId.HasValue && booking.UserId == userId.Value)
                                status = SlotStatus.Booked;
                            else
                                status = SlotStatus.Full;
                        }
                        else if (slot.Status == SlotStatus.Closed)
                        {
                            status = SlotStatus.Closed;
                        }

                        calendarItems.Add(new FacilityBookingSlotDto
                        {
                            SlotId = slot.Id,
                            StartTime = time,
                            EndTime = subEnd,
                            StartDate = date,
                            EndDate = date,
                            Status = status,
                            Note = slotDetail?.Note ?? booking?.Note ?? "",
                            FinalPrice = slotDetail?.FinalPrice ?? price?.FinalPrice ?? 0,
                            UserId = booking?.UserId
                        });
                    }
                }
            }

            return new ApiResponse<FacilityBookingCalendarDto>(new FacilityBookingCalendarDto
            {
                FacilityId = facility.Id,
                Name = facility.Name,
                Address = facility.Address,
                Description = facility.Description,
                ImageUrl = facility.ImageUrl,
                Calendar = calendarItems
            });
        }




        public async Task<ApiResponse<SlotDetailDto>> GetCalendarSlotDetailAsync(
        Guid slotId,
        DateTime date,
        TimeSpan startTime,
        TimeSpan endTime)
        {
            var slot = await _unitOfWork.FacilityTimeSlotRepository.GetByIdWithFacilityAndOwnerAsync(slotId);
            if (slot == null)
                return new ApiResponse<SlotDetailDto>("Slot not found.");

            if (startTime < slot.StartTime || endTime > slot.EndTime)
                return new ApiResponse<SlotDetailDto>("Time range doesn't belong to this slot.");

            // Lấy slot detail trước để ưu tiên trạng thái từ chủ sân
            var slotDetail = await _unitOfWork.SlotDetailRepository
                .GetBySlotAndTimeAsync(slot.Id, date, startTime, endTime);

            var booking = await _unitOfWork.BookingRepository
                .GetBookingBySlotAndDateAndTimeAsync(slotId, date, startTime, endTime);

            var price = await _unitOfWork.FacilityPriceRepository.GetByTimeSlotIdAsync(slotId);

            var facility = slot.Facility;
            var owner = await _userManager.FindByIdAsync(facility.OwnerId.ToString());

            // ✅ Ưu tiên SlotDetail.Status nếu có
            SlotStatus status;
            if (slotDetail != null)
            {
                status = slotDetail.Status;
            }
            else if (booking != null)
            {
                if (booking.Status == BookingStatus.Confirmed)
                    status = SlotStatus.Booked;
                else if (booking.Status == BookingStatus.Pending)
                    status = SlotStatus.Pending;
                else
                    status = slot.Status;
            }
            else
            {
                status = slot.Status;
            }

            var dto = new SlotDetailDto
            {
                SlotId = slot.Id,
                StartTime = startTime,
                EndTime = endTime,
                StartDate = date,
                EndDate = date,
                Status = status,
                Note = slotDetail?.Note ?? booking?.Note ?? string.Empty,

                BasePrice = slotDetail?.BasePrice ?? price?.BasePrice ?? 0,
                Coefficient = slotDetail?.Coefficient ?? price?.Coefficient ?? 1,
                FinalPrice = slotDetail?.FinalPrice
                ?? ((slot.Status == SlotStatus.Available || slot.Status == SlotStatus.Closed)
                 ? price?.FinalPrice ?? 0
                 : 0),
                Deposit = slotDetail?.Deposit ?? ((price?.FinalPrice ?? 0) * 0.3m),
                PriceImageUrl = price?.ImageUrl ?? string.Empty,

                FacilityName = facility?.Name ?? string.Empty,
                FacilityAddress = facility?.Address ?? string.Empty,
                FacilityImageUrl = facility?.ImageUrl ?? string.Empty,

                CustomerName = booking?.CustomerName ?? string.Empty,
                CustomerEmail = booking?.CustomerEmail ?? string.Empty,
                CustomerPhone = booking?.CustomerPhone ?? string.Empty,

                OwnerFullName = owner?.FullName ?? string.Empty,
                OwnerUserName = owner?.UserName ?? string.Empty,
                OwnerPhone = owner?.Phone ?? string.Empty
            };

            return new ApiResponse<SlotDetailDto>(dto);
        }


        public async Task<ApiResponse<string>> UpdateSlotStatusByOwnerAsync(
        Guid slotId, DateTime date, TimeSpan startTime, TimeSpan endTime, SlotStatus status)
        {
            var slot = await _unitOfWork.FacilityTimeSlotRepository.GetByIdAsync(slotId);
            if (slot == null)
                return new ApiResponse<string>("Slot not found.");

            if (startTime < slot.StartTime || endTime > slot.EndTime)
                return new ApiResponse<string>("Time range is outside the defined slot.");

            var slotDetail = await _unitOfWork.SlotDetailRepository
                .GetBySlotAndTimeAsync(slotId, date, startTime, endTime);

            bool isConfirmed = false;
            bool isRejected = false;
            if (slotDetail == null)
            {
                var price = await _unitOfWork.FacilityPriceRepository.GetByTimeSlotIdAsync(slotId);

                var basePrice = price?.BasePrice ?? 0;
                var coefficient = price?.Coefficient ?? 1;
                var finalPrice = basePrice * coefficient;

                slotDetail = new SlotDetail
                {
                    Id = Guid.NewGuid(),
                    SlotId = slotId,
                    Date = date,
                    StartTime = startTime,
                    EndTime = endTime,
                    Status = status,

                    BasePrice = basePrice,
                    Coefficient = coefficient,
                    FinalPrice = finalPrice,
                    Deposit = finalPrice * 0.3m,

                    CreatedDate = DateTime.UtcNow,
                    UpdatedDate = DateTime.UtcNow
                };

                await _unitOfWork.SlotDetailRepository.AddAsync(slotDetail);
            }
            else
            {
                // Kiểm tra nếu chuyển từ Pending → Booked
                if (slotDetail.Status == SlotStatus.Pending && status == SlotStatus.Booked)
                {
                    isConfirmed = true;
                }
                // Kiểm tra nếu từ chối: giữ nguyên Pending nhưng có mô tả
                else if (slotDetail.Status == SlotStatus.Pending && status == SlotStatus.Pending)
                {
                    isRejected = true;
                }

                slotDetail.Status = status;
                slotDetail.UpdatedDate = DateTime.UtcNow;
                await _unitOfWork.SlotDetailRepository.UpdateAsync(slotDetail);
            }

            var booking = await _unitOfWork.BookingRepository
                .GetBookingBySlotAndDateAndTimeAsync(slotId, date, startTime, endTime);

            if (isConfirmed && booking != null && booking.Status == BookingStatus.Pending)
            {
                booking.Status = BookingStatus.Confirmed;
                booking.UpdatedDate = DateTime.UtcNow;
                await _unitOfWork.BookingRepository.UpdateAsync(booking);

                var facility = await _unitOfWork.FacilityRepository.GetFacilityByIdAsync(slot.FacilityId);
                var customerEmail = booking.CustomerEmail;
                var customerName = booking.CustomerName;

                if (!string.IsNullOrEmpty(customerEmail))
                {
                    var placeholders = new Dictionary<string, string>
        {
            { "CustomerName", customerName },
            { "FacilityName", facility?.Name ?? "Sân thể thao" },
            { "FacilityAddress", facility?.Address ?? "Địa chỉ chưa cập nhật" },
            { "BookingDate", date.ToString("dd/MM/yyyy") },
            { "BookingTime", $"{startTime:hh\\:mm} - {endTime:hh\\:mm}" },
            { "Price", booking.FinalPrice.ToString("N0") + " VND" },
            { "Note", string.IsNullOrWhiteSpace(booking.Note) ? "Không có ghi chú" : booking.Note },
            { "PayUrl", string.IsNullOrEmpty(booking.ImageUrl) ? "" : booking.ImageUrl }
        };

                    var emailSent = await _emailTemplateService.SendFromTemplateAsync(
                        "BookingConfirmed",
                        customerEmail,
                        placeholders
                    );

                    Console.WriteLine($"✅ Email xác nhận đã gửi đến {customerEmail}: {emailSent.Message}");
                }
            }
            else if (isRejected && booking != null && booking.Status == BookingStatus.Pending)
            {
                var facility = await _unitOfWork.FacilityRepository.GetFacilityByIdAsync(slot.FacilityId);
                var customerEmail = booking.CustomerEmail;
                var customerName = booking.CustomerName;

                if (!string.IsNullOrEmpty(customerEmail))
                {
                    if (!slotDetail.Note?.Contains("[OWNER_REJECTED]") ?? true)
                    {
                        slotDetail.Note = $"{slotDetail.Note?.Trim()} [OWNER_REJECTED]".Trim();
                    }

                    var placeholders = new Dictionary<string, string>

        {
            { "CustomerName", customerName },
            { "FacilityName", facility?.Name ?? "Sân thể thao" },
            { "FacilityAddress", facility?.Address ?? "Địa chỉ chưa cập nhật" },
            { "BookingDate", date.ToString("dd/MM/yyyy") },
            { "BookingTime", $"{startTime:hh\\:mm} - {endTime:hh\\:mm}" },
            { "Note", string.IsNullOrWhiteSpace(slotDetail.Note) ? "Không có ghi chú" : slotDetail.Note }
        };
                    var emailSent = await _emailTemplateService.SendFromTemplateAsync(
                        "BookingRejected",
                        customerEmail,
                        placeholders
                    );

                    Console.WriteLine($"📩 Email từ chối đã gửi đến {customerEmail}: {emailSent.Message}");
                }
            }

            await _unitOfWork.CompleteAsync();
            return new ApiResponse<string>(true, "Slot status updated successfully.");
        }

        public async Task<ApiResponse<string>> MarkBookingAsCompletedByOwnerAsync(Guid bookingId, Guid ownerId)
        {
            var booking = await _unitOfWork.BookingRepository.GetBookingByIdWithDetailsAsync(bookingId);
            if (booking == null)
                return new ApiResponse<string>("Booking not found.");

            if (booking.Facility?.OwnerId != ownerId)
                return new ApiResponse<string>("You are not authorized to complete this booking.");

            if (booking.Status != BookingStatus.Confirmed)
                return new ApiResponse<string>("Only bookings with 'Confirmed' status can be marked as 'Completed'.");

            booking.Status = BookingStatus.Completed;
            booking.UpdatedDate = DateTime.UtcNow;

            await _unitOfWork.BookingRepository.UpdateAsync(booking);
            await _unitOfWork.CompleteAsync();

            return new ApiResponse<string>(true, "Booking has been marked as completed.");
        }
    }
}
