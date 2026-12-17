using AutoMapper;
using GymManagementSystem.BLL.Common;
using GymManagementSystem.BLL.Services.Members.Interfaces;
using GymManagementSystem.BLL.Services.Sessions.Interfaces;
using GymManagementSystem.BLL.Services.Sessions.ViewModels;
using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Models.Enums;
using Microsoft.Extensions.Logging;


namespace GymManagementSystem.BLL.Services.Sessions.Classes
{
    public class SessionService : ISessionService
    {
        private readonly IUnitOfWork uow;
        private readonly IMapper mapper;
        private readonly ILogger<Session> log;

        public SessionService(IUnitOfWork Uow, IMapper Mapper, ILogger<Session> logger)
        {
            uow = Uow;
            mapper = Mapper;
            log = logger;
        }

        public async Task<int> CountOfBookedSlots(int SessionId)
        {
            var query = await uow.Srepo.GetCountOfBookedSlots(SessionId);
            return query;
        }

        public async Task<Result<IEnumerable<SessionViewModel?>>> GetAllSessionsAsync()
        {
            var Sessions = await uow.Srepo.GetSessionWithTrainerAndCategoryAsync(null);

            var ViewModels = Sessions.Select( x => new SessionViewModel
            {
                Id = x.Id,
                Capacity = x.Capacity,
                CategoryName = x.Category.CategoryName,
                Description = x.Description,
                TrainerName = x.Trainer.Name,
                EndDate = x.EndDate,
                StartDate = x.StartDate,
            }).ToList();

            foreach(var s in ViewModels)
                s.AvailableSlots = s.Capacity - await uow.Srepo.GetCountOfBookedSlots(s.Id);

            log.LogInformation("All Sessions Retrieved Sucessfully");
            return Result<IEnumerable<SessionViewModel?>>.OK(ViewModels);
        }

        public async Task<Result> CreateSessionAsync(CreateSessionVM Vm)
        {
            try
            {
                if (Vm.EndDate <= Vm.StartDate)
                {
                    log.LogError("Session Cannot Start And Finish In Same Moment Or Finish Before It Even Starts");
                    return Result.ValidationFailed("End Date Cannot Be Earlier Than Start Date Or Equal !!!");
                }
                    
                if (Vm.StartDate <= DateTime.Now)
                {
                    log.LogError("Session Cannot Start In The Past Nor Be At This Exact Moment");
                    return Result.ValidationFailed("Start Date Must Be Set In The Future");
                }
                    
                if (Vm.Capacity < 1 || Vm.Capacity > 25)
                {
                    log.LogError("Capacity Must Be Between 1 and 25");
                    return Result.ValidationFailed("Capacity Must Be Between 1 and 25");
                }
                    


                var trainer = await uow.GetRepo<Trainer>().GetByIdAsync(Vm.TrainerId);
                if (trainer == null)
                {
                    log.LogError("Trainer Not Found");
                    return Result.NotFound("Trainer Not Found");
                }
                    

                var Category = await uow.GetRepo<Category>().GetByIdAsync(Vm.CategoryId);
                if (Category == null)
                {
                    log.LogError("Category Not Found");
                    return Result.NotFound("Category Not Found");
                }
                    

                var IsValid = Enum.TryParse<Specialty>(Category.CategoryName, true, out var categorySpeciality);
                if (!IsValid || trainer.Specialty != categorySpeciality)
                {
                    log.LogError("Session Cannot Be Created, Trainer's Speciality Does Not Match Session Category");
                    return Result.ValidationFailed("Session Cannot Be Created, Trainer's Speciality Does Not Match Session Category");
                }
                    

                var session = new Session
                {
                    Description = Vm.Description,
                    StartDate = Vm.StartDate,
                    EndDate = Vm.EndDate,
                    Capacity = Vm.Capacity,
                    TrainerId = Vm.TrainerId,
                    CategoryId = Vm.CategoryId,
                };

                await uow.GetRepo<Session>().AddAsync(session);

                var result = await uow.SaveChangesAsync() > 0;

                if (result)
                {
                    log.LogInformation("Session Created Successfully");
                    return Result.OK();
                }

                else
                {
                    log.LogError("Session Not Created");
                    return Result.Failed("Session Creation Failed");
                }
            }

            catch
            {
                log.LogError("Internal Server Error");
                return Result.Failed("Internal Server Error");
            }
        }

        public async Task<Result<IEnumerable<CategorySelectVM>>> GetCategoriesForDropDownAsync()
        {
            var data = await uow.GetRepo<Category>().GetAllAsync();

            var VMs = data.Select(x => new CategorySelectVM
            {
                Id = x.Id,
                Name = x.CategoryName
            });

            log.LogInformation("Information For Session Drop Down List Retrieval Succeeded");
            return Result<IEnumerable<CategorySelectVM>>.OK(VMs);
        }

        public async Task<Result<IEnumerable<TrainerSelectVM>>> GetTrainersForDropDownAsync()
        {
            var data = await uow.GetRepo<Trainer>().GetAllAsync();

            var VMs = data.Select(x => new TrainerSelectVM
            {
                Id = x.Id,
                Name = x.Name
            });

            log.LogInformation("Information For Session Drop Down List Retrieval Succeeded");
            return Result<IEnumerable<TrainerSelectVM>>.OK(VMs);
        }

        public async Task<Result> EditSession(EditSessionVM vm)
        {
            if (vm.StartDate < DateTime.Now)
                return Result.ValidationFailed("Session Already Started Cannot Edit It!");
            if (vm.EndDate < DateTime.Now)
                return Result.ValidationFailed("Session Already Ended Cannot Edit It!");
            if (vm.StartDate == DateTime.Now || vm.EndDate == DateTime.Now)
                return Result.ValidationFailed("Session Started Or Ended Recently!");
            if (vm.Capacity > 25 || vm.Capacity < 1)
                return Result.ValidationFailed("Session Started Or Ended Recently!");
            if (vm.StartDate.DayOfWeek != vm.EndDate.DayOfWeek)
                return Result.ValidationFailed("A Session Cannot Be Throughout Days Or Starts In The Evening And End At Early Morning (12 AM : 4 AM)");
            if (vm.StartDate == vm.EndDate)
                return Result.ValidationFailed("Session Cannot Start And End In The Same Time");
            
            var SessionToEdit = await  uow.Srepo.GetSessionByIdAsync(vm.Id);

            SessionToEdit.Capacity = vm.Capacity;
            SessionToEdit.StartDate = vm.StartDate;
            SessionToEdit.EndDate = vm.EndDate;

            await uow.GetRepo<Session>().UpdateAsync(SessionToEdit);
            var result = await uow.SaveChangesAsync() > 0;
            if (result)
                return Result.OK();
            return Result.Failed("Internal Server Error!");


        }

        public async Task<Result> Delete(int id)
        {
            var Session = await uow.Srepo.GetSessionByIdWithoutIncludeAsync(id);
            if (Session.StartDate < DateTime.Now && Session.EndDate > DateTime.Now)
                return Result.Failed("Session In Progress Cannot Be Deleted");
            await uow.GetRepo<Session>().DeleteAsync(Session);
            var result = await uow.SaveChangesAsync() > 0;
            if (result)
                return Result.OK();
            return Result.Failed("Internal Server Error");
        }
        public async Task<Result<EditSessionVM>> GetSessionToUpdate(int id)
        {
            var session = await uow.Srepo.GetSessionByIdAsync(id);
            var mapped = new EditSessionVM
            {
                StartDate = session.StartDate,
                EndDate = session.EndDate,
                Capacity = session.Capacity,
            };
            return Result<EditSessionVM>.OK(mapped);
        }
    }
}
