using GymManagementSystem.BLL.Attachments;
using GymManagementSystem.BLL.Common;
using GymManagementSystem.BLL.Services.Members.Interfaces;
using GymManagementSystem.BLL.Services.Members.ViewModels;
using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Logging;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;

namespace GymManagementSystem.BLL.Services.Members.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IUnitOfWork Uow;
        private readonly ILogger<Member> log;
        private readonly IAttachmentService attachment;

        public MemberService(IUnitOfWork uow, ILogger<Member> Log, IAttachmentService Attachment)
        {
            Uow = uow;
            log = Log;
            attachment = Attachment;
        }

        public async Task<Result> AddMemberAsync(CreateMemberViewModel viewmodel)
        {
            try
            {
                var members = await Uow.GetRepo<Member>().GetAllAsync();

                bool IsNotUniquePhone = members.Any(x => x.Phone == viewmodel.Phone);
                bool IsNotUniqueEmail = members.Any(x => x.Email == viewmodel.Email);

                if (IsNotUniquePhone)
                {
                    log.LogError("Phone {Phone} Is Not Unique", viewmodel.Phone);
                    return Result.ValidationFailed("Phone Is Not Unique");
                }
                    

                if (IsNotUniqueEmail)
                {
                    log.LogError("Email {Email} Is Not Unique", viewmodel.Email);
                    return Result.ValidationFailed("Email Is Not Unique");
                }


                var photoName = await attachment.UploadAsync(viewmodel.photofile.OpenReadStream(), viewmodel.photofile.FileName, "MemberPhotos"); // Attachement Service Application


                var Member = new Member()
                {
                    DateOfBirth = viewmodel.DateOfBirth,
                    Email = viewmodel.Email,
                    Gender = viewmodel.Gender,
                    Name = viewmodel.Name,
                    Phone = viewmodel.Phone,
                    BuildingNumber = viewmodel.BuildingNumber,
                    City = viewmodel.City,
                    Street = viewmodel.Street,
                    Photo = photoName,
                    HealthRecord = new HealthRecord()
                    {
                        BloodType = viewmodel.HealthRecordViewModel.BloodType,
                        Height = viewmodel.HealthRecordViewModel.Height,
                        Weight = viewmodel.HealthRecordViewModel.Weight,
                        Note = viewmodel.HealthRecordViewModel.Note,
                    }
                };
                
                await Uow.GetRepo<Member>().AddAsync(Member);
                var result = await Uow.SaveChangesAsync() > 0;
                

                if (result)
                {
                    log.LogInformation("Member {Member} Added Successfully", Member);
                    return Result.OK();
                }
                else
                {
                    attachment.DeleteAsync("MemberPhotos", photoName);
                    log.LogError("Member {Member} Not Created", Member);
                    return Result.Failed("Member Not Created");
                }

                //Or
                //return await MemRepo.AddAsync(Member);
            }

            catch (Exception ex)
            {
                attachment.DeleteAsync("MemberPhotos", viewmodel.photofile.FileName);
                log.LogError("Internal Server Error");
                return Result.Failed("Internal Server Error");

            }
        }

        public async Task<Result> DeleteMemberAsync(int Id)
        {
            try
            {
                if (Id == null || Id <= 0)
                {
                    log.LogError("Id Cannot Be null Or 0");
                    return Result.Failed("Id Cannot Be Null, 0 Or Less Than 0");
                }
                    

                var member = await Uow.GetRepo<Member>().GetByIdAsync(Id);
                if (member == null)
                {
                    log.LogError("Member Searched Is Null");
                    return Result.NotFound("Member Is Not Found");
                }
                    
                 
                await Uow.GetRepo<Member>().DeleteAsync(member);
                var result = await Uow.SaveChangesAsync() > 0;
                if (result)
                {
                    log.LogInformation("Member Deleted Successfully");
                    return Result.OK();
                }
                else
                {
                    log.LogError("Deletion Failed");
                    return Result.Failed("Member Deletion Failed");
                }
                    
            }

            catch 
            {
                log.LogError("Internal Server Error");
                return Result.Failed("Internal Server Error"); 
            }
        }

        public async Task<Result<MemberDetailViewModel>> GetDetailsById(int? id)
        {
            if (id != null && id > 0)
            {
                var members = await Uow.Mrepo.GetMembersWithRelatedData(id.Value);
                if (members == null) 
                {
                    log.LogError("Member {members} Not Found", members); 
                    return Result<MemberDetailViewModel>.NotFound("Member Not Found!");
                } 

                var memb = new MemberDetailViewModel()
                {
                    Id = id.Value,
                    Photo = members.Photo,
                    Phone = members.Phone,
                    Name = members.Name,
                    Email = members.Email,
                    Gender = members.Gender.ToString(),
                    DateOfBirth = members.DateOfBirth.ToString("d/M/yyyy"),
                    //Address = $"{member.Address?.BuildingNumber} - {member.Address?.Street} - {member.Address?.City}", /*After Adding The Owning Uncomment This Line*/
                    BuildingNumber = members.BuildingNumber,
                    City = members.City,
                    Street = members.Street,
                    MembershipStartDate = members.Memberships.Where(x => x.IsActive).Select(x => x.CreatedAt).FirstOrDefault().ToString(),
                    MembershipEndDate = members.Memberships.Where(x => x.IsActive).Select(x => x.EndDate).FirstOrDefault().ToString(),
                    PlanName = members.Memberships.Where(x => x.IsActive).Select(x => x.Plan.Name).FirstOrDefault() ?? "N/A"

                };

                log.LogInformation("Member Retrieved Successfully");
                return Result<MemberDetailViewModel>.OK(memb);
            }

            else
            {
                log.LogError("Internal Server Error");
                return Result<MemberDetailViewModel>.Failed("Id Cannot Be Null Or Less Than 0");
            }
        }

        public async Task<Result<HealthRecordViewModel?>> GetHealthRecordDetails(int Id)
        {
            var query = await Uow.Mrepo.GetMemberWithHealthRecord(Id);

            if(query.HealthRecord == null)
            {
                log.LogError("Health Record {query} Not Found", query);
                return Result<HealthRecordViewModel>.NotFound("Health Record Not Found");
            }

            var HR = new HealthRecordViewModel()
            {
                Height = query.HealthRecord.Height,
                Weight = query.HealthRecord.Weight,
                Note = query.HealthRecord.Note,
                BloodType = query.HealthRecord.BloodType
            };

            log.LogInformation("Health Record {HR} Retrieved Successfully", HR);
            return Result<HealthRecordViewModel>.OK(HR);
        }

        public async Task<Result<IEnumerable<MemberViewModel>>> GetMembersAsync() // Put CRUD OPS ALSO HERE
        {
            var members = await Uow.Mrepo.GetAllAsync();

            var mappedmembers = members.Select(x => new MemberViewModel()
            {
                Photo = x.Photo,
                Phone = x.Phone,
                Name = x.Name,
                Email = x.Email,
                Gender = x.Gender.ToString(),
                Id = x.Id,
            });

            log.LogInformation("Member Retrieved Successfully");
            return Result<IEnumerable<MemberViewModel>>.OK(mappedmembers);

            //var MemberVMs = new List<MemberViewModel>();

            //foreach (var member in members)
            //{
            //    var memberVm = new MemberViewModel()
            //    {
            //        Id = member.Id,
            //        Email = member.Email,
            //        Gender = member.Gender.ToString(), // THIS IS CALLED MANUAL MAPPING, AND THERE IS AUTOMATIC USING AUTOMAPPER PACKAGE
            //        Name = member.Name,
            //        Phone = member.Phone,
            //        Photo = member.Photo,
            //    };

            //    MemberVMs.Add(memberVm);
            //}

            //return MemberVMs;
        }
        // RECHECK FOR RESEARCH AND REMINDER DOWN
        public async Task<Result<MemberToUpdateViewModel?>> GetMemberToUpdateAsync(int Id)
        {
            if (Id == null || Id <= 0)
            {
                log.LogError("Id Cannot Be Null Or 0 Or Less");
                return Result<MemberToUpdateViewModel>.Failed("Id Cannot Be Null Or 0 Or Less");
            }
                

            var member = await Uow.Mrepo.GetByIdAsync(Id);

            if (member == null) 
            {
                log.LogError("Member Not Found"); return Result<MemberToUpdateViewModel>.NotFound("Member Not Found");
            } 

            var model = new MemberToUpdateViewModel()
            {
                Id = member.Id,
                Email = member.Email,
                Phone = member.Phone,
                Name = member.Name,
                Photo = member.Photo,
                BuildingNumber = member.BuildingNumber,
                City = member.City ?? "N/a",
                Street = member.Street ?? "N/a",
            };
            log.LogInformation("Member To Be Updated Retrieved Successfully");
            return Result<MemberToUpdateViewModel>.OK(model); ;

        }
        // RECHECK FOR RESEARCH AND REMINDER DOWN
        public async Task<Result> UpdateMemberAsync(MemberToUpdateViewModel viewmodel)
        {
            try
            {
                if (viewmodel == null)
                {
                    log.LogError("Nothing Was Inserted To Update Member"); return Result.NotFound("Not Found");
                }

                var members = await Uow.Mrepo.GetAllAsync();
                bool IsNotUniquePhone = members.Any(x => x.Phone == viewmodel.Phone && x.Id != viewmodel.Id); //What if the viewmodel returned from the controller with email and phone unchanged then the validation query would return not unique its accquired by the same user then add the Id clause!!!
                bool IsNotUniqueEmail = members.Any(x => x.Email == viewmodel.Email && x.Id != viewmodel.Id); //What if the viewmodel returned from the controller with email and phone unchanged then the validation query would return not unique its accquired by the same user then add the Id clause!!!
                if (IsNotUniquePhone)
                {
                    log.LogError($"Phone Is Not Unique {viewmodel.Phone}", viewmodel.Phone);
                    return Result.ValidationFailed("Phone Is Not Unique");
                }
                if (IsNotUniqueEmail)
                {
                    log.LogError($"Email  Is Not Unique {viewmodel.Email}", viewmodel.Email);
                    return Result.ValidationFailed("Email Is Not Unique");
                }
                    

                var member = await Uow.Mrepo.GetByIdAsync(viewmodel.Id);

                if (member == null)
                {
                    log.LogError("Member Not Found"); 
                    return Result.NotFound("Not Found");
                }

                member.Phone = viewmodel.Phone;
                member.Email = viewmodel.Email;
                member.BuildingNumber = viewmodel.BuildingNumber;
                member.City = viewmodel.City;
                member.Street = viewmodel.Street;

                await Uow.Mrepo.UpdateAsync(member);
                var result = await Uow.SaveChangesAsync() > 0;
                if (result)
                {
                    log.LogInformation("Member Updated Successfully");
                    return Result.OK();
                }
                else
                {
                    log.LogError("Member Update Failed");
                    return Result.Failed("Member Update Failed");
                }
            }

            catch
            {
                log.LogError("Member Update Failed");
                return Result.Failed("Internal Server Error");
            }
        }
    }
}
