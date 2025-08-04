using Linkdev.IKEA.BLL.Dtos.DepartmentsDTOs;
using Linkdev.IKEA.DAL.DomainModel.Departments;
using Linkdev.IKEA.DAL.Presistence.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.IKEA.BLL.Services
{
    public interface IDepartmentService
    {
        
        public IEnumerable<DepartmentDTOs> GetAllDepts();
       
        public DepartmentDetails? GetDeptsById(int id);

        int AddDepts(CreatedDepartmentDTOs Entity);

        int UpdateDepts(UpdatedDepartmentDTOs Entity);
        bool DeleteDepts(Department Entity);
       
       
      
       
    }
}
