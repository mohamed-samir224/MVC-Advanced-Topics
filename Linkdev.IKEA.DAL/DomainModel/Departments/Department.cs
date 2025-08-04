using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Linkdev.IKEA.DAL.DomainModel.Employees;

namespace Linkdev.IKEA.DAL.DomainModel.Departments
{
    public class Department : Modelbase
    {
        [Required]
        public string Code { get; set; } = null!;
        [Required]
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        [Required]
        public DateTime CreationDate { get; set; }

        public ICollection<Employee> Employees { get; set;} = new List<Employee>();

        
    }
}
