using Linkdev.IKEA.DAL.Common.Enums;
using Linkdev.IKEA.DAL.DomainModel.Departments;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.IKEA.DAL.DomainModel.Employees
{
    public class Employee : Modelbase
    {

        [Required]
        [MaxLength(50,ErrorMessage ="max length is 50 chars ")]
        [MinLength(10,ErrorMessage ="min length is 10 chars ")]
        public string Name { get; set; } = null!;

        [Range(22,30)]
        public int? Age { get; set; }

        [RegularExpression(@"^[0-9]{1,3}-[a-zA-z]{5,10}-[a-zA-z]{4,10}-[a-zA-z]{5,10}$" 
                          ,ErrorMessage ="Address Must Be Like 123-Street-City-Country")]
        public string? Address { get; set; }

        [DataType(DataType.Currency)]
        public decimal Salary { get; set; }
        [Display(Name = "Is Active")]
        public bool IsActive { get; set; }

        [EmailAddress]
        [DataType(DataType.EmailAddress)]
        public string? Email { get; set; }
        [Phone]
        [DataType(DataType.PhoneNumber)]
        public string? PhoneNumber { get; set; }

        [Display(Name="Hiring Date")]
        public DateOnly HiringDate { get; set; }

        public Gender Gender { get; set; }
        public EmployeeType EmployeeType { get; set; }

        public string? Image {  get; set; }
        public int? DepartmentId { get; set; }

        public Department? Department { get; set; }
    }
}
