using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.IKEA.BLL.Dtos.DepartmentsDTOs
{
    public class CreatedDepartmentDTOs
    {

        [Required]
        public string Code { get; set; } = null!;
        [Required]
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;

        public DateTime CreationDate { get; set; }

    }
}
