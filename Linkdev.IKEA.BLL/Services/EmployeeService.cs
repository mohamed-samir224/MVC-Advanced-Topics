using Linkdev.IKEA.BLL.Dtos.DepartmentsDTOs;
using Linkdev.IKEA.BLL.Dtos.EmployeesDTOs;
using Linkdev.IKEA.BLL.Service.Attachments;
using Linkdev.IKEA.DAL.DomainModel.Departments;
using Linkdev.IKEA.DAL.DomainModel.Employees;
using Linkdev.IKEA.DAL.Presistence.Repositories;
using Linkdev.IKEA.DAL.UnitOfWork;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linkdev.IKEA.BLL.Services
{
    public class EmployeeService : IEmployeeService
    {

            //private readonly IEmployeeReposatory _EmployeeReposatory;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAttachmentServices _attachmentServices;

        public EmployeeService(IUnitOfWork unitOfWork , IAttachmentServices attachmentServices)
            {
            //_EmployeeReposatory = EmployeeReposatory;
            _unitOfWork = unitOfWork;
            _attachmentServices = attachmentServices;
        }

        public IEnumerable<EmployeeDTOs> GetAllEmployees(string? Search)
        {

            var Emps = _unitOfWork.EmployeeReposatory
                .GetAllAsQuerable()
                .Where(E => !E.IsDeleted && (string.IsNullOrEmpty(Search) || E.Name.ToLower().Contains(Search.ToLower())))
                .Select(Emp => new EmployeeDTOs() 
            {

                    Id = Emp.Id,
                    Name = Emp.Name,
                    Age = Emp.Age,
                    Address = Emp.Address,
                    Salary = Emp.Salary,
                    Email = Emp.Email,
                    IsActive = Emp.IsActive,
                    Gender = nameof(Emp.Gender),
                    EmployeeType = nameof(Emp.EmployeeType),
            });

            return (Emps);
            ///var Employee = new EmployeeDTOs()
            ///{
            ///    Id = Entity.Id,
            ///    Name = Entity.Name,
            ///    Age = Entity.Age,
            ///    Address = Entity.Address,
            ///    Salary = Entity.Salary,
            ///    Email = Entity.Email,
            ///    IsActive = Entity.IsActive,
            ///    PhoneNumber = Entity.PhoneNumber,
            ///    HiringDate = Entity.HiringDate,
            ///    Gender = Entity.Gender,
            ///    EmployeeType = Entity.EmployeeType,
            ///};

           
        }

        public EmployeeDetails? GetEmployeeById(int id)
        {

            var Emp = _unitOfWork.EmployeeReposatory.GetById(id);

            if (Emp is not null) 
            {
                return  new EmployeeDetails()
                {
                    Id = Emp.Id,
                    Name = Emp.Name,
                    Age = Emp.Age,
                    Address = Emp.Address,
                    Salary = Emp.Salary,
                    Email = Emp.Email,
                    IsActive = Emp.IsActive,
                    Gender = Emp.Gender,
                    EmployeeType = Emp.EmployeeType,


                };
            }

            return null;
        

        }
        public int AddEmployees(CreatedEmployeeDTOs Entity)
        {
            
            var Employee = new Employee() 
            {
            
                Name = Entity.Name,
                Age = Entity.Age,
                Address = Entity.Address,
                Salary = Entity.Salary,
                Email = Entity.Email,
                IsActive = Entity.IsActive,
                PhoneNumber = Entity.PhoneNumber,
                HiringDate = Entity.HiringDate,
                Gender = Entity.Gender,
                EmployeeType = Entity.EmployeeType,
                
           
            };

            if(Entity.Image is not null)
            Employee.Image = _attachmentServices.Upload(Entity.Image, "Imags");

           _unitOfWork.EmployeeReposatory.Add(Employee);
           return _unitOfWork.Complete();
            

        }

        public int UpdateEmployee(UpdatedEmployeeDTOs Entity)
        {
            var Employee = new Employee()
            {
                Id=Entity.Id,
                Name = Entity.Name,
                Age = Entity.Age,
                Address = Entity.Address,
                Salary = Entity.Salary,
                Email = Entity.Email,
                IsActive = Entity.IsActive,
                PhoneNumber = Entity.PhoneNumber,
                HiringDate = Entity.HiringDate,
                Gender = Entity.Gender,
                EmployeeType = Entity.EmployeeType,


            };

            _unitOfWork.EmployeeReposatory.Update(Employee);
            return _unitOfWork.Complete();

        }
        public bool DeleteEmployee(Employee Employee)
        {
            ///if (Employee is not null)
            ///    return{ 
            ///    var MappedDeleted = new Employee()
            ///    {
            ///        Id = Employee.Id,
            ///        Name = Employee.Name,
            ///        Age= Employee.Age,
            ///        Address = Employee.Address,
            ///        Salary = Employee.Salary,
            ///        Email = Employee.Email,
            ///        IsActive = Employee.IsActive,
            ///        PhoneNumber = Employee.PhoneNumber,
            ///        HiringDate = Employee.HiringDate,
            ///        Gender = Employee.Gender,
            ///        EmployeeType = Employee.EmployeeType,
            ///    };
            ///    var Deleted = _EmployeeReposatory.Delete(MappedDeleted);
            ///};
            ///if (Employee == null) throw new ArgumentNullException();
            ///var Mapped = new Employee() 
            ///{
            ///    Id = Employee.Id,
            ///    Name = Employee.Name,
            ///    Age= Employee.Age,
            ///    Address = Employee.Address,
            ///    Salary = Employee.Salary,
            ///    Email = Employee.Email,
            ///    IsActive = Employee.IsActive,
            ///    PhoneNumber = Employee.PhoneNumber,
            ///    HiringDate = Employee.HiringDate,
            ///    Gender = Employee.Gender,
            ///    EmployeeType = Employee.EmployeeType,
            ///};   
            ///return (_EmployeeReposatory.Delete(Mapped)); 

            var Emp = _unitOfWork.EmployeeReposatory.GetById(Employee.Id);

            if (Emp is not null)
            {
                _unitOfWork.EmployeeReposatory.Delete(Emp);
            }

            return false;

        }


    }
}
