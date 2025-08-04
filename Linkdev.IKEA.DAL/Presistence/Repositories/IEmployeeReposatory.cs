using Linkdev.IKEA.DAL.DomainModel.Departments;
using Linkdev.IKEA.DAL.DomainModel.Employees;
using Linkdev.IKEA.DAL.Presistence.Repositories._Genaric;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.IKEA.DAL.Presistence.Repositories
{
    public interface IEmployeeReposatory :IGenaricReposatory<Employee>
    {
       
    }
}
