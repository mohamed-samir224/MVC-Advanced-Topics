using System.ComponentModel.DataAnnotations;

namespace Linkdev.IkEA.PL.Models.Department
{
    public class DepartmentEditViewModel
    {
        //public int Id { get; set; }


        [Required]
        public string Code { get; set; } = null!;
        [Required]
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;

        public DateTime CreationDate { get; set; }
    }
}
