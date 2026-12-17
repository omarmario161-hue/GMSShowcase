//using GymManagementSystem.DAL.Contexts;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.DependencyInjection;
//using System.ComponentModel.DataAnnotations;

//namespace GymManagementSystem.DAL.Models
//{
//    public class IsUniqueDA : ValidationAttribute
//    {
//        private readonly Type _type;
//        private readonly string _propertyName;

//        public IsUniqueDA(Type type, string propertyName)
//        {
//            _type = type;
//            _propertyName = propertyName;
//        }

//        protected override ValidationResult? IsValid(
//            object? value,
//            ValidationContext validationContext)
//        {
//            if (value == null)
//                return ValidationResult.Success;

//            var db = validationContext.GetService<GymDbContext>();

//            var property = _type.GetProperty(_propertyName);

//            var exists = db.Set(_type)
//                .AsEnumerable()
//                .Any(x => Equals(property.GetValue(x), value));

//            return exists
//                ? new ValidationResult(ErrorMessage ?? $"{_propertyName} already exists!")
//                : ValidationResult.Success;
//        }
//    }
//}