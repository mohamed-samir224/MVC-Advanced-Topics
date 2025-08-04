using Linkdev.IKEA.BLL.Dtos.DepartmentsDTOs;
using Linkdev.IKEA.DAL.DomainModel.Departments;
using Linkdev.IKEA.DAL.Presistence.Repositories;
using Linkdev.IKEA.DAL.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.IKEA.BLL.Services
{
    public class DepartmentService : IDepartmentService
    {

        //private readonly IDepartmentReposatory _departmentReposatory;
        private readonly IUnitOfWork _unitOfWork;

        public DepartmentService(IUnitOfWork unitOfWork)
        {
            //_departmentReposatory = departmentReposatory;
            _unitOfWork = unitOfWork;
        }


        public IEnumerable<DepartmentDTOs> GetAllDepts()
        {
            var departments = _unitOfWork.DepartmentReposatory.GetAllAsQuerable().Where(E => !E.IsDeleted)
                .Select(department => new DepartmentDTOs()
                {
                    Id=department.Id,
                    Code = department.Code,
                    Name = department.Name,
                    Description = department.Description,
                    CreationDate = department.CreationDate,

                });
        return departments;
        
        }

        //public IEnumerable<DepartmentDTOs> GetAllDepts()
        //{

        //    var dept = _departmentReposatory.GetAll();

        //   var  deptt =new DepartmentDTOs() 
        //   {
           
        //       Id = dept[0].
           
           
        //   };
        //}

        //public IQueryable<DepartmentDTOs> GetAllDepts()
        //{
        //    var departments = _departmentReposatory.GetAllAsQuerable()
        //        .Select(department => new DepartmentDTOs()
        //        {
        //            Code = department.Code,
        //            Name = department.Name,
        //            Description = department.Description,
        //            CreationDate = department.CreationDate,



        //        });
        //    return departments;
        //}

        public DepartmentDetails? GetDeptsById(int id)
        {
            var department = _unitOfWork.DepartmentReposatory.GetById(id);

            if (department is not null) 
             return new DepartmentDetails()
                {
                    Id = department.Id,
                    Code = department.Code,
                    Name = department.Name,
                    Description = department.Description,
                    CreationDate = department.CreationDate,
                };

            return null;

            
        }

        public int AddDepts(CreatedDepartmentDTOs Entity)
        {
            var department = new Department()
            {
                
                Code = Entity.Code,
                Name = Entity.Name,
                Description = Entity.Description,
                CreationDate = Entity.CreationDate,

            };

             _unitOfWork.DepartmentReposatory.Add(department);
            return _unitOfWork.Complete();
            

        }

        public int UpdateDepts(UpdatedDepartmentDTOs Entity)
        {
            //var department = _departmentReposatory.GetById(Entity.Id);
            var department = new Department()
            { 
            
            Id =Entity.Id,
            Code = Entity.Code,
            Name = Entity.Name,
            Description = Entity.Description,
            CreationDate = Entity.CreationDate,
            };

            _unitOfWork.DepartmentReposatory.Update(department);
            return _unitOfWork.Complete();
        }
        public bool DeleteDepts(Department Entity)
        {
            var department = _unitOfWork.DepartmentReposatory.GetById(Entity.Id);

            if (department is not null)
                _unitOfWork.DepartmentReposatory.Delete(department);
            

            return false;
        }

       
    }
}
