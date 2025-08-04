using Linkdev.IKEA.BLL.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.IKEA.BLL.Dtos.DepartmentsDTOs
{
    public class DepartmentDetails
    {


        public int Id { get; set; }
        [Required(ErrorMessage = "Code not found")]
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        [Display(Name = "Date OF Creation ")]
        public DateTime CreationDate { get; set; }
    }
}
