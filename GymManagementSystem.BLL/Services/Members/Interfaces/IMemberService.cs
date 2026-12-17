using GymManagementSystem.BLL.Common;
using GymManagementSystem.BLL.Services.Members.ViewModels;
using GymManagementSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.Members.Interfaces
{
    public interface IMemberService
    {
        public Task<Result<IEnumerable<MemberViewModel>>> GetMembersAsync(); // Put CRUD OPS ALSO HERE

        public Task<Result> AddMemberAsync(CreateMemberViewModel viewmodel);

        public Task<Result<MemberDetailViewModel>> GetDetailsById(int? id);

        public Task<Result<HealthRecordViewModel?>> GetHealthRecordDetails(int Id);

        public Task<Result<MemberToUpdateViewModel?>> GetMemberToUpdateAsync(int Id);

        public Task<Result> UpdateMemberAsync(MemberToUpdateViewModel viewmodel);

        public Task<Result> DeleteMemberAsync(int Id);
    }
}
