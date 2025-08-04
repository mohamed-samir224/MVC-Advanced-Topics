using Linkdev.IKEA.BLL.Dtos.DepartmentsDTOs;
using Linkdev.IKEA.BLL.Services;
using Linkdev.IKEA.DAL.DomainModel.Departments;
using Linkdev.IKEA.DAL.DomainModel.Employees;
using Linkdev.IKEA.DAL.Presistence.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.DotNet.Scaffolding.Shared.Messaging;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using NuGet.Protocol.Plugins;

namespace Linkdev.IkEA.PL.Controllers
{
    [Authorize]
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _employeeService;
        private readonly ILogger<EmployeeController> _logger;
        private readonly IWebHostEnvironment _environment;
        public EmployeeController(IWebHostEnvironment environment, IEmployeeService employeeService , ILogger<EmployeeController> Logger)
        {
            _employeeService = employeeService;
            
            _logger = Logger;
            _environment = environment;
        }

        [HttpGet]
        public IActionResult Index(string? Search)
        {
			var Employees = _employeeService.GetAllEmployees(Search);
			return View(Employees);
        }
		

		[HttpGet]
        public IActionResult Create([FromServices]IDepartmentService departmentService)
        {
            //ViewData["Departments"] =departmentService.GetAllDepts();
            return View();
        }
        [HttpPost]
        public IActionResult Create(CreatedEmployeeDTOs Employee)
        {
            if (!ModelState.IsValid)
                return View(Employee);
            
            var message = string.Empty;
            try
            {
                var result = _employeeService.AddEmployees(Employee);
                if (result > 0)
                {
                    TempData["Message"] = "Created";
                    return RedirectToAction(nameof(Index));
                }
                else
                    TempData["Message"] = "Not Created";
                return View(Employee);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex , ex.Message);
                if(_environment.IsDevelopment())
                    message = ex.Message;
                else 
                    message = "not in dev";
                return View(Employee);
            }
        }

        [HttpGet]
        public IActionResult Update(int? id ,[FromServices] IDepartmentService departmentService)
        {
            if (id is null)
                return BadRequest();

            //ViewData["Departments"] = departmentService.GetAllDepts();

            var Emp = _employeeService.GetEmployeeById(id.Value);

            if (Emp is null)
                return NotFound();



            var NeMP = new UpdatedEmployeeDTOs()
            {

                Id = Emp.Id,
                Name = Emp.Name,
                Age = Emp.Age,
                Address = Emp.Address,
                Salary = Emp.Salary,
                PhoneNumber = Emp.PhoneNumber,
                HiringDate=Emp.HiringDate,
                Email = Emp.Email,
                IsActive = Emp.IsActive,
                Gender = Emp.Gender,
                EmployeeType = Emp.EmployeeType,
                Image = Emp.Image,

            };


            return View(NeMP);

            
        }

        [HttpPost]
        public IActionResult Update(UpdatedEmployeeDTOs Employee) 
        {

            if (!ModelState.IsValid)
               return View(Employee);


            var message = string.Empty;

            try
            {

                var result = _employeeService.UpdateEmployee(Employee);

                if (result > 0)
                    return RedirectToAction(nameof(Create));

                return View(Employee);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex , ex.Message);

                message =_environment.IsDevelopment()? ex.Message : "Not in dev";
                  
                return View(Employee);
            }
        
        
        }

        public IActionResult Details(int? id)
        {
            if(id is  null)
                return NotFound();

            var Emp = _employeeService.GetEmployeeById(id.Value);
            return View(Emp);

            
        }


        [HttpGet]
        public IActionResult Delete(int? id)
        {
            if (id is null)
                return BadRequest();

            var DeletedEmp = _employeeService.GetEmployeeById(id.Value);

            if (DeletedEmp is null)
                return NotFound();

            var Mapped = new DeletedEmployeeDTOs()
            {

                Id = DeletedEmp.Id,

                Name = DeletedEmp.Name,
                Address = DeletedEmp.Address,
                Age = DeletedEmp.Age,
                Salary = DeletedEmp.Salary,
                Email = DeletedEmp.Email,
                EmployeeType = DeletedEmp.EmployeeType,
                Gender = DeletedEmp.Gender,
                Image = DeletedEmp.Image,
                IsActive = DeletedEmp.IsActive,
            };
            
            return View(Mapped);



        }


        [HttpPost]
        public IActionResult Delete(DeletedEmployeeDTOs Employee)
        {



            var message = string.Empty;
            try
            {
                if (Employee is null)
                    return NotFound();

                var Mapped = new Employee() 
                {
                
                Id = Employee.Id,
                Name = Employee.Name,
                Address = Employee.Address,
                Age = Employee.Age,
                Salary = Employee.Salary,
                IsActive = Employee.IsActive,
                Gender = Employee.Gender,
                Email = Employee.Email,
                EmployeeType = Employee.EmployeeType,
                PhoneNumber = Employee.PhoneNumber,
                Image = Employee.Image,

                };


                var Deleted = _employeeService.DeleteEmployee(Mapped);

                if (Deleted is { })
                {
                    RedirectToAction(nameof(Index));
                }

                message = "any";
               // return View(Employee);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);

                message = _environment.IsDevelopment() ? ex.Message : "Not in dev";

            }
            // ModelState.AddModelError(string.Empty, message);
            return RedirectToAction(nameof(Index));
        }

    }
}
