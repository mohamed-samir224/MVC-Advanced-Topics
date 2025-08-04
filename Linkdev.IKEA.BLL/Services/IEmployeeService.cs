using Linkdev.IKEA.BLL.Dtos.DepartmentsDTOs;
using Linkdev.IKEA.BLL.Dtos.EmployeesDTOs;
using Linkdev.IKEA.DAL.DomainModel.Departments;
using Linkdev.IKEA.DAL.DomainModel.Employees;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.IKEA.BLL.Services
{
    public interface IEmployeeService
    {


        public IEnumerable<EmployeeDTOs> GetAllEmployees(string? Search);

        public EmployeeDetails? GetEmployeeById(int id);

        int AddEmployees(CreatedEmployeeDTOs Entity);

        int UpdateEmployee(UpdatedEmployeeDTOs Entity);
        bool DeleteEmployee(Employee Entity);






    }
}
