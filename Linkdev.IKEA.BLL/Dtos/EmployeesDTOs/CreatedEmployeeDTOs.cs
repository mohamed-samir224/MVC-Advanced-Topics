using Linkdev.IKEA.DAL.Common.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.IKEA.BLL.Dtos.DepartmentsDTOs
{
    public class CreatedEmployeeDTOs
    {

        [Required(ErrorMessage ="Name Required Ya3m")]
        [MaxLength(50, ErrorMessage = "max length is 50 chars ")]
        [MinLength(10, ErrorMessage = "min length is 10 chars ")]
        public string Name { get; set; } = null!;



        public int? Age { get; set; }


        [Required]

        [RegularExpression(@"^[0-9]{1,3}-[a-zA-z]{5,10}-[a-zA-z]{4,10}-[a-zA-z]{5,10}$"
                          , ErrorMessage = "Address Must Be Like 123-Street-City-Country")]
        public string? Address { get; set; }

        

        public decimal Salary { get; set; }


        [EmailAddress]
        public string? Email { get; set; }
        
        
        [Phone]
        [Display(Name= "Phone Number")]
        public string? PhoneNumber { get; set; }


        [Display(Name = "Hiring Date")]
        public DateOnly HiringDate { get; set; }


        [Display(Name = "Is Active")]
        public bool IsActive { get; set; }


        public Gender Gender { get; set; }
        public EmployeeType EmployeeType { get; set; }

        public IFormFile? Image { get; set; }

        [Display(Name="Department")]
        public int? DepartmentId { get; set; }
    }
}
