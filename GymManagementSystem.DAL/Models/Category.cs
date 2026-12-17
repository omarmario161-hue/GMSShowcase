using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.DAL.Models
{
    public class Category : BaseEntity
    {
        public int Id { get; set; }

        public string CategoryName { get; set; } = default;

        public ICollection<Session> Sessions { get; set; } = default;
    }
}
