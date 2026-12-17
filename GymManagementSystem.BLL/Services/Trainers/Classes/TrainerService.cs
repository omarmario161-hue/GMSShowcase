using FluentValidation;
using GymManagementSystem.BLL.Common;
using GymManagementSystem.BLL.Services.Members.Interfaces;
using GymManagementSystem.BLL.Services.Trainers.Interfaces;
using GymManagementSystem.BLL.Services.Trainers.Validations;
using GymManagementSystem.BLL.Services.Trainers.Viewmodels;
using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Models.Enums;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.Trainers.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<Trainer> logger;
        private readonly IValidator<CreateTrainerVM> _validator;
        private readonly IValidator<UpdateTrainerVM> ValidatorUpdate;

        public TrainerService(IUnitOfWork unitOfWork, ILogger<Trainer> _logger, IValidator<CreateTrainerVM> validator, IValidator<UpdateTrainerVM> validatorUpdate)
        {
            _unitOfWork = unitOfWork;
            logger = _logger;
            _validator = validator;
            ValidatorUpdate = validatorUpdate;
        }

        public async Task<Result> AddTrainer(CreateTrainerVM vm)
        {
            var validationResult = _validator.Validate(vm);
            if (!validationResult.IsValid)
            {
                var ErrorMessage = string.Join("|", validationResult.Errors.Select(x => x.ErrorMessage));
                logger.LogError(ErrorMessage);
                return Result.ValidationFailed(ErrorMessage);
            }

            var Trainers = await _unitOfWork.GetRepo<Trainer>().GetAllAsync();
            var Members = await _unitOfWork.GetRepo<Member>().GetAllAsync();
            bool IsNotUniquePhone = Members.Any(x => x.Phone == vm.Phone);
            bool IsNotUniqueEmail = Members.Any(x => x.Email == vm.Email);
            bool IsNotUniquePhoneT = Trainers.Any(x => x.Phone == vm.Phone && x.Id != vm.Id);
            bool IsNotUniqueEmailT = Trainers.Any(x => x.Email == vm.Email && x.Id != vm.Id);

            if (IsNotUniquePhone || IsNotUniqueEmail || IsNotUniquePhoneT || IsNotUniqueEmailT)
                return Result.ValidationFailed("Phone Number Or Email Inserted Not Unique");

            var Trainer = new Trainer
            {
                Name = vm.Name,
                Email = vm.Email,
                Phone = vm.Phone,
                DateOfBirth = vm.DateOfBirth,
                Gender = vm.Gender,
                BuildingNumber = vm.BuildingNumber,
                City = vm.City,
                Street = vm.Street,
                Specialty = vm.Speciality
            };

            await _unitOfWork.GetRepo<Trainer>().AddAsync(Trainer);
            var result = await _unitOfWork.SaveChangesAsync() > 0;
            if (result)
            {
                logger.LogInformation($"Trainer {Trainer.Name} Added Successfully");
                return Result.OK();
            }
            else
            {
                logger.LogError($"Trainer {Trainer.Name} Was Not Added, Internal Server Error");
                return Result.Failed($"Trainer {Trainer.Name} Was Not Added, Internal Server Error");
            }
        }

        public async Task<Result> DeleteTrainer(int id)
        {
            var trainer = await _unitOfWork.GetRepo<Trainer>().GetByIdAsync(id);
            await _unitOfWork.GetRepo<Trainer>().DeleteAsync(trainer);
            var result = await _unitOfWork.SaveChangesAsync() > 0;
            if (result)
            {
                logger.LogInformation($"Trainer With Id {id} Deleted Successfully");
                return Result.OK();
            }
            else
            {
                logger.LogInformation($"Trainer With Id {id} Was Not Deleted");
                return Result.Failed("Internal Server Error");
            }
        }

        public async Task<Result> EditTrainerInfo(UpdateTrainerVM vm)
        {
            try
            {
                var validationResult = await ValidatorUpdate.ValidateAsync(vm);
                if (!validationResult.IsValid)
                {
                    var ErrorMessage = string.Join("|", validationResult.Errors.Select(x => x.ErrorMessage));
                    logger.LogError(ErrorMessage);
                    return Result.ValidationFailed(ErrorMessage);
                }

                var Trainers = await _unitOfWork.GetRepo<Trainer>().GetAllAsync();
                bool IsNotUniquePhoneT = Trainers.Any(x => x.Phone == vm.Phone && x.Id != vm.Id);
                bool IsNotUniqueEmailT = Trainers.Any(x => x.Email == vm.Email && x.Id != vm.Id);

                if (IsNotUniquePhoneT || IsNotUniqueEmailT)
                    return Result.ValidationFailed("Phone Number Or Email Inserted Not Unique");

                var trainer = await _unitOfWork.GetRepo<Trainer>().GetByIdAsync(vm.Id);
                if (trainer == null)
                {
                    logger.LogError("Trainer Not Found");
                    return Result.NotFound("Not Found");
                }

                trainer.BuildingNumber = vm.BuildingNumber;
                trainer.City = vm.City;
                trainer.Street = vm.Street;
                trainer.Phone = vm.Phone;
                trainer.Specialty = vm.Speciality;
                trainer.Email = vm.Email;

                await _unitOfWork.GetRepo<Trainer>().UpdateAsync(trainer);
                var result = await _unitOfWork.SaveChangesAsync() > 0;

                if (result)
                {
                    logger.LogInformation("Trainer Updated Successfully");
                    return Result.OK();
                }
                else
                {
                    logger.LogError("Trainer Update Failed");
                    return Result.Failed("Trainer Update Failed");
                }
            }
            catch (Exception ex)
            {
                logger.LogError("Internal Server Error");
                return Result.Failed("Internal Server Error");
            }
                
        }

        public async Task<Result<IEnumerable<GetAllTrainersVM>>> GetAllTrainersAsync()
        {
            var result = await _unitOfWork.GetRepo<Trainer>().GetAllAsync();

            var mapped = result.Select(x => new GetAllTrainersVM
            {
                Id = x.Id,
                Name = x.Name,
                Email = x.Email,
                Phone = x.Phone,
                Specialty = x.Specialty
            });

            return Result<IEnumerable<GetAllTrainersVM>>.OK(mapped);
        }

        public async Task<Result<GetTrainerDetailsVM>> GetTrainerDetails(int id)
        {
            var Trainer = await _unitOfWork.GetRepo<Trainer>().GetByIdAsync(id);
            logger.LogInformation($"Retrieved Details Of Trainer {Trainer.Id} {Trainer.Name}");
            var mapped = new GetTrainerDetailsVM
            {
                Name = Trainer.Name,
                DateOfBirth = Trainer.DateOfBirth,
                City = Trainer.City,
                BuildingNumber = Trainer.BuildingNumber,
                Street = Trainer.Street,
                Email = Trainer.Email,
                Gender = Trainer.Gender,
                Phone = Trainer.Phone,
                Specialty = Trainer.Specialty
            };
            return Result<GetTrainerDetailsVM>.OK(mapped);
        }
        public async Task<Result<UpdateTrainerVM>> GetTrainerToUpdateById(int id)
        {
            var trainer = await _unitOfWork.GetRepo<Trainer>().GetByIdAsync(id);
            if (trainer == null)
                return Result<UpdateTrainerVM>.NotFound($"Trainer Was Not Found With Id {id}");
            var mapped = new UpdateTrainerVM
            {
                Name = trainer.Name,
                City = trainer.City,
                BuildingNumber = trainer.BuildingNumber,
                Street = trainer.Street,
                Email = trainer.Email,
                Phone = trainer.Phone,
                Speciality = trainer.Specialty
            };
            return Result<UpdateTrainerVM>.OK(mapped);
        }
    }
}
