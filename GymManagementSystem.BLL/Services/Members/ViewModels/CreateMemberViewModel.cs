using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Models.Enums;
using GymManagementSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Http;

namespace GymManagementSystem.BLL.Services.Members.ViewModels
{
    public class CreateMemberViewModel
    {
        public IFormFile photofile { get; set; }

        public string Name { get; set; } = default!;

        //[IsUniqueDA(typeof(Member), nameof(Member.Phone), ErrorMessage = "Phone Already Exists")]
        public string Email { get; set; } = default!;

        //[IsUniqueDA(typeof(Member), nameof(Member.Phone), ErrorMessage = "Phone Already Exists")]
        public string Phone { get; set; } = default!;

        public DateOnly DateOfBirth { get; set; }

        public Gender Gender { get; set; }

        public int BuildingNumber { get; set; }
        public string City { get; set; } = default!;

        public string Street { get; set; } = default!;

        public HealthRecordViewModel HealthRecordViewModel { get; set; } = default!;
    }
}
