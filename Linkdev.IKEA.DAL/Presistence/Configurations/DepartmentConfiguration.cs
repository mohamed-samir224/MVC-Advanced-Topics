using Linkdev.IKEA.DAL.DomainModel.Departments;
using Linkdev.IKEA.DAL.Presistence.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.IKEA.DAL.Presistence.Configurations
{
    public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.Property(d => d.Id).UseIdentityColumn(10, 10);
            builder.Property(d => d.Name).HasColumnType("varchar(50)").IsRequired();
            builder.Property(d => d.Code).HasColumnType("varchar(20)");
            builder.Property(d => d.Description).HasColumnType("varchar(200)");
            builder.Property(d => d.CreationOn ).HasDefaultValueSql("GetUTCDATE()");
            builder.Property(d => d.LastModifiedOn).HasDefaultValueSql("Getdate()");

            builder.HasMany(d => d.Employees)
                .WithOne(E=>E.Department)
                .OnDelete(DeleteBehavior.SetNull);

        }
    }
}
