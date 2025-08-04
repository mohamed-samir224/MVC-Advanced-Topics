using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.IKEA.DAL.DomainModel
{
    public class Modelbase
    {
        public int Id { get; set; }
        public bool IsDeleted { get; set; }
        public int CreationBy { get; set; }
        public DateTime CreationOn { get; set; }

        public int LastModifiedBy { get; set; }
        public DateTime LastModifiedOn { get;set; }

    }
}
