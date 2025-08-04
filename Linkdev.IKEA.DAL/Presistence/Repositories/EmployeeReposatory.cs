using Linkdev.IKEA.DAL.DomainModel.Employees;
using Linkdev.IKEA.DAL.Presistence.Data;
using Linkdev.IKEA.DAL.Presistence.Repositories._Genaric;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.IKEA.DAL.Presistence.Repositories
{
    public class EmployeeReposatory : GenaricReposatory<Employee>,IEmployeeReposatory 
    {
        public EmployeeReposatory(ApplicationDbContext dbContext):base(dbContext)
        {
                
        }

    }
}
