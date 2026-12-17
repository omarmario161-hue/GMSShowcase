using AutoMapper;
using AutoMapper.Execution;
using GymManagementSystem.BLL.Common;
using GymManagementSystem.BLL.Services.Bookings.Interfaces;
using GymManagementSystem.BLL.Services.Bookings.Viewmodels;
using GymManagementSystem.BLL.Services.Members.Classes;
using GymManagementSystem.BLL.Services.Members.Interfaces;
using GymManagementSystem.BLL.Services.Memberships.Viewmodels;
using GymManagementSystem.BLL.Services.Sessions.ViewModels;
using GymManagementSystem.DAL.Models;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Security.Cryptography.Xml;
using System.Text;
using Member = GymManagementSystem.DAL.Models.Member;

namespace GymManagementSystem.BLL.Services.Bookings.Classes
{
    public class BookingService : IBookingService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<MemberSession> _log;

        public BookingService(IUnitOfWork unitOfWork, ILogger<MemberSession> log)
        {
            _unitOfWork = unitOfWork;
            _log = log;
        }

        public async Task<Result> CancelBookingAsync(int MemberId, int SessionId)
        {
            var session = await _unitOfWork.Srepo.GetSessionByIdAsync(SessionId);
            if (session is null) {
                _log.LogError($"Session With {SessionId} Was Not Found");
                return Result.NotFound("Session Not Found");
            } 

            if (session.StartDate <= DateTime.Now)
                return Result.Failed("Cant Canel a booking for a session that already started");

            var booking = await _unitOfWork.Brepo.FirstOrDefaultAsync(b => b.SessionId == SessionId && b.MemberId == MemberId);

            if (booking is null) return Result.NotFound("Booking Not Found");

            await _unitOfWork.Brepo.DeleteAsync(booking);
            //session.Capacity = session.Capacity - 1;
            //await _unitOfWork.GetRepo<Session>().UpdateAsync(session);

            var result = await _unitOfWork.SaveChangesAsync() > 0;
            if (result)
            {
                return Result.OK();
            }
                
            return Result.Failed("Internal Server Error");

        }

        public async Task<Result> CreateNewBookingAsync(CreateBookingVM vm)
        {
            var session = await _unitOfWork.Srepo.GetSessionByIdAsync(vm.SessionId);
            if (session == null)
            {
                return Result.NotFound("Session Was Not Found");
            }

            if (session.StartDate <= DateTime.Now)
                return Result.Failed("Session Already Started!");
            if (session.EndDate <= DateTime.Now)
                return Result.Failed("Session Ended!");
            var HasMembership = await _unitOfWork.MSrepo.CheckAnyAsync(x => x.MemberId == vm.MemberId && x.EndDate > DateTime.Now);

            if (!HasMembership)
                return Result.Failed("No Active Membership For Member!");

            var IsBookedAlready = await _unitOfWork.Brepo.AnyAsync(x=>x.MemberId == vm.MemberId && x.SessionId == vm.SessionId);
            if(IsBookedAlready)
                return Result.Failed("Session Already Booked");

            var CapacityCheck = await _unitOfWork.Srepo.GetCountOfBookedSlots(vm.SessionId);
            if (CapacityCheck > session.Capacity)
                return Result.Failed("Session's Capacity Already Full");

            await _unitOfWork.Brepo.AddAsync(new MemberSession
            {
                MemberId = vm.MemberId,
                SessionId = vm.SessionId,
            });
            //session.Capacity = session.Capacity + 1;
            //session.
            //await _unitOfWork.GetRepo<Session>().UpdateAsync(session);

            var result = await _unitOfWork.SaveChangesAsync() > 0;
            if (result)
            {
                return Result.OK();
            }
                
            return Result.Failed("Internal Server Error");
        }

        public async Task<Result<IEnumerable<MemberSelectListVM>>> GetMembersForDropDownAsync(int SessionId)
        {
            var booking = await _unitOfWork.Brepo.GetAllAsync(x => x.SessionId == SessionId);
            var bookedMembers = booking.Select(x => x.MemberId);

            var UnbookedMembers = await _unitOfWork.GetRepo<Member>().GetAllAsync(x => !bookedMembers.Contains(x.Id));
            var mapped = UnbookedMembers.Select(x => new MemberSelectListVM
            {
                Name = x.Name,
                Id = x.Id
            });

            return Result<IEnumerable<MemberSelectListVM>>.OK(mapped);
        }

        public async Task<IEnumerable<MemberForSessionVM>> GetMembersForOngoingSessionByIdAsync(int sessionId)
        {
            var bookings = await _unitOfWork.Brepo.GetSessionByIdAsync(sessionId);
            var Only = bookings.Where(x => x.IsAttended == false);
            return Only.Select(b => new MemberForSessionVM
            {
                MemberId = b.MemberId,
                SessionId = b.SessionId,
                MemberName = b.Member.Name,
                BookedDate = b.CreatedAt.ToString("yyyy-mm-dd HH:mm"),
            }).ToList();
        }

        public async Task<Result<IEnumerable<MemberForSessionVM>>> GetMembersForSessionByIdAsync(int SessionId)
        {
            var bookings = await _unitOfWork.Brepo.GetSessionByIdAsync(SessionId);

            var mapped = bookings.Select(b => new MemberForSessionVM
            {
                MemberId = b.MemberId,
                SessionId = b.SessionId,
                MemberName = b.Member.Name,
                BookedDate = b.CreatedAt.ToString("yyyy-MM-dd HH:mm"),
                Attended = b.IsAttended
            });

            return Result<IEnumerable<MemberForSessionVM>>.OK(mapped);

        }

        public async Task<IEnumerable<MemberForSessionVM>> GetMembersForUpComingSessionByIdAsync(int sessionId)
        {
            var bookings = await _unitOfWork.Brepo.GetSessionByIdAsync(sessionId);

            return bookings.Select(b => new MemberForSessionVM
            {
                MemberId = b.MemberId,
                SessionId = b.SessionId,
                MemberName = b.Member.Name,
                BookedDate = b.CreatedAt.ToString("yyyy-mm-dd HH:mm"),
                Attended = b.IsAttended
            }).ToList();
        }

        public async Task<Result<IEnumerable<SessionViewModel>>> GetSessionsAsync()
        {
            var bookings = await _unitOfWork.Srepo.GetSessionWithTrainerAndCategoryAsync(s => s.EndDate >= DateTime.Now);
            if (!bookings.Any()) Result<IEnumerable<SessionViewModel>>.NotFound("Neither Upcoming Nor Ongoing Sessions Was Found");

            var mapped = bookings.Select(x => new SessionViewModel
            {
                Id = x.Id,
                StartDate = x.StartDate,
                EndDate = x.EndDate,
                Description = x.Description,
                Capacity = x.Capacity,
                TrainerName = x.Trainer.Name,
                CategoryName = x.Category.CategoryName,
            }).ToList();

            foreach (var session in mapped)
            {
                session.AvailableSlots = session.Capacity - await _unitOfWork.Srepo.GetCountOfBookedSlots(session.Id);
            }

            return Result<IEnumerable<SessionViewModel>>.OK(mapped);

        }

        public async Task<Result> MarkAttendance(int MemberId, int SessionId)
        {
            var booking = await _unitOfWork.Brepo.FirstOrDefaultAsync(x=> x.MemberId == MemberId && x.SessionId == SessionId);

            if(booking == null) return Result.NotFound("Booking Not Found");

            booking.IsAttended = true;
            booking.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Brepo.UpdateAsync(booking);

            var result = await _unitOfWork.SaveChangesAsync() > 0;

            if (result)
                return Result.OK();
            return Result.Failed("Internal Server Error");
        }
    }
}
