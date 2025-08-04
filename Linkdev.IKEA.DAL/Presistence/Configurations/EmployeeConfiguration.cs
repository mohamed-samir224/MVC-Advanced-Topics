using Linkdev.IKEA.DAL.Common.Enums;
using Linkdev.IKEA.DAL.DomainModel.Employees;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.IKEA.DAL.Presistence.Configurations
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.Property(E => E.Name).IsRequired().HasColumnType("varchar(50)");
            builder.Property(E => E.Address).HasColumnType("Varchar(100)");
            builder.Property(E => E.Salary).HasColumnType("decimal(18,2)");
            builder.Property(E => E.Gender).HasConversion
                (
                (Gender) => Gender.ToString(),
                (Gender) => (Gender)Enum.Parse(typeof(Gender) , Gender)
                );
          

            builder.Property(E => E.EmployeeType).HasConversion
                (
                (EmployeeType) => EmployeeType.ToString(),
                (EmployeeType) => (EmployeeType)Enum.Parse(typeof(EmployeeType), EmployeeType)
                );

            

        }
    }
}
