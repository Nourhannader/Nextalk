using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Ef.Data;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using Microsoft.Extensions.DependencyInjection;

namespace nextalk.Ef.Attribute
{
    public class UniqueAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null)
                return ValidationResult.Success;

            var dbContext = validationContext.GetService<ApplicationDbContext>();
            if (dbContext == null)
                throw new InvalidOperationException("DbContext not available");

            var email = value.ToString();
            if (email == null)
                return new ValidationResult("Value cannot be null.");

            var entityType = validationContext.ObjectType;
            var propertyName = validationContext.MemberName;

            var exists = dbContext.Users.Any(u => u.Email == email);
            if (exists)
                return new ValidationResult($"{propertyName} must be unique.");

            return ValidationResult.Success;
        }
    }
}
