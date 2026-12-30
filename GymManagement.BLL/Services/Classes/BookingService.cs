using AutoMapper;
using GymManagement.BLL.Common;
using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.VIewModels.BookingViewModels;
using GymManagement.BLL.VIewModels.MembershipViewModels;
using GymManagement.BLL.VIewModels.SessionViewModels;
using GymManagement.DAL.Data.Models;
using GymManagement.DAL.Repositories.Interfaces;

namespace GymManagement.BLL.Services.Classes
{
    public class BookingService : IBookingService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public BookingService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SessionViewModel>?> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = await _unitOfWork.SessionRepository.GetAllSessionsWithTrainerAndCategoryAsync(ct: ct);
            if (!sessions.Any()) return null;

            var mappedSessions = _mapper.Map<IEnumerable<SessionViewModel>>(sessions).ToList();
            foreach (var session in mappedSessions)
            {
                var bookedSlots = await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(session.Id, ct);
                session.AvailableSlots = session.Capacity - bookedSlots;
            }

            return mappedSessions;
        }

        public async Task<IEnumerable<MemberForSessionViewModel>> GetMembersForUpcomingBySessionIdAsync(int sessionId, CancellationToken ct = default)
        {
            var bookings = await _unitOfWork.BookingRepository.GetMembersBySessionIdAsync(sessionId, ct);
            return _mapper.Map<IEnumerable<MemberForSessionViewModel>>(bookings);
        }

        public async Task<IEnumerable<MemberForSessionViewModel>> GetMembersForOngoingBySessionIdAsync(int sessionId, CancellationToken ct = default)
        {
            var bookings = await _unitOfWork.BookingRepository.GetMembersBySessionIdAsync(sessionId, ct);
            return _mapper.Map<IEnumerable<MemberForSessionViewModel>>(bookings);
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default)
        {
            var members = await _unitOfWork.GetRepository<Member>().GetAllAsync(ct: ct);
            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
        }

        public async Task<Result> CreateBookingAsync(CreateBookingViewModel model, CancellationToken ct = default)
        {
            var session = await _unitOfWork.SessionRepository.GetByIdAsync(model.SessionId, ct: ct);
            if (session is null) return Result.NotFound("Session not found");
            if (session.StartDate <= DateTime.Now) return Result.Fail("Cannot book a session that has already started");

            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(model.MemberId, ct: ct);
            if (member is null) return Result.NotFound("Member not found");

            var hasActiveMembership = await _unitOfWork.MembershipRepository
                .AnyAsync(m => m.MemberId == model.MemberId && m.EndDate > DateTime.Now, ct);
            if (!hasActiveMembership) return Result.Fail("Member does not have an active membership");

            var alreadyBooked = await _unitOfWork.BookingRepository
                .AnyAsync(b => b.SessionId == model.SessionId && b.MemberId == model.MemberId, ct);
            if (alreadyBooked) return Result.Fail("Member is already booked for this session");

            var bookedSlotsCount = await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(model.SessionId, ct);
            if (bookedSlotsCount >= session.Capacity) return Result.Fail("No available slots for this session");

            var booking = _mapper.Map<Booking>(model);
            booking.CreatedAt = DateTime.Now;

            _unitOfWork.BookingRepository.Add(booking);
            var result = await _unitOfWork.SaveChangesAsync(ct);

            return result > 0 ? Result.Ok() : Result.Fail("Failed to create booking");
        }

        public async Task<Result> CancelBookingAsync(int memberId, int sessionId, CancellationToken ct = default)
        {
            var session = await _unitOfWork.SessionRepository.GetByIdAsync(sessionId, ct: ct);
            if (session is null) return Result.NotFound("Session not found");
            if (session.StartDate <= DateTime.Now) return Result.Fail("Cannot cancel a booking for a session that has already started");

            var booking = await _unitOfWork.BookingRepository
                .FirstOrDefaultAsync(b => b.SessionId == sessionId && b.MemberId == memberId, tracking: true, ct: ct);
            if (booking is null) return Result.NotFound("Booking not found");

            _unitOfWork.BookingRepository.Delete(booking);
            var result = await _unitOfWork.SaveChangesAsync(ct);

            return result > 0 ? Result.Ok() : Result.Fail("Failed to cancel booking");
        }

        public async Task<Result> MarkAttendedAsync(int memberId, int sessionId, CancellationToken ct = default)
        {
            var booking = await _unitOfWork.BookingRepository
                .FirstOrDefaultAsync(b => b.MemberId == memberId && b.SessionId == sessionId, tracking: true, ct: ct);
            if (booking is null) return Result.NotFound("Booking not found");

            booking.IsAttended = true;
            booking.UpdatedAt = DateTime.Now;

            _unitOfWork.BookingRepository.Update(booking);
            var result = await _unitOfWork.SaveChangesAsync(ct);

            return result > 0 ? Result.Ok() : Result.Fail("Failed to mark as attended");
        }
    }
}
