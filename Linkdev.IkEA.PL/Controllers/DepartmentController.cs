using AutoMapper;
using Linkdev.IkEA.PL.Models.Department;
using Linkdev.IKEA.BLL.Dtos.DepartmentsDTOs;
using Linkdev.IKEA.BLL.Services;
using Linkdev.IKEA.DAL.DomainModel;
using Linkdev.IKEA.DAL.DomainModel.Departments;
using Linkdev.IKEA.DAL.UnitOfWork;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.DotNet.Scaffolding.Shared.Messaging;
using NuGet.Protocol.Plugins;
using System.Security.Principal;

namespace Linkdev.IkEA.PL.Controllers
{
	[Authorize]
	public class DepartmentController : Controller
    {
        private readonly IWebHostEnvironment _environment;
        private readonly IMapper _mapper;
        
        private readonly ILogger<DepartmentController> _logger;
        private readonly IDepartmentService _departmentService;

        public DepartmentController(IDepartmentService departmentService ,ILogger<DepartmentController> logger , IWebHostEnvironment environment , IMapper mapper)
        {
            _environment = environment;
            _mapper = mapper;
            
            _logger = logger;
            _departmentService = departmentService;
        }
        [HttpGet]
        public IActionResult Index()
        {


            var department = _departmentService.GetAllDepts();
            return View(department);
            
        }
        [HttpGet]
        public IActionResult Create()
        {
            
                return View();
        }
        [HttpPost]
        public IActionResult Create(CreatedDepartmentDTOs Dept)
        {
            #region comment
            //if (!ModelState.IsValid)
            //    return View(Dept);

            //var message = string.Empty;
            //try
            //{

            //    //var DepartmentVm = new CreatedDepartmentDTOs() 
            //    //{

            //    //    Code= Dept.Code,
            //    //    Name= Dept.Name,
            //    //    Description= Dept.Description,
            //    //    CreationDate= Dept.CreationDate,

            //    //};

            //    var result = _departmentService.AddDepts(Dept);
            //    if (result > 0)

            //        TempData["Message"] = "Dept Created ";

            //    else

            //        TempData["Message"] = "Dept Not Created ";

            //    return RedirectToAction(nameof(Index));


            //}
            //catch (Exception ex)
            //{
            //    _logger.LogError(ex, ex.Message);

            //    if (_environment.IsDevelopment())
            //        message = ex.Message;
            //    else
            //        message = "not dev";
            //    return View(Dept);
            //}
            #endregion
            if (!ModelState.IsValid)
                return NotFound();

            var Message = string.Empty;
            try
            {

                var addds = _departmentService.AddDepts(Dept);

                if (addds > 0)
                {
                    TempData["Message"] = "Created";

                    return RedirectToAction(nameof(Index));
                }
                else
                    TempData["Message"] = " Cant Created";

                return View(Dept);
            }
            catch ( Exception  ex)
            {
                _logger.LogError(ex, ex.Message);
                Message = _environment.IsDevelopment() ? ex.Message : "Error Not in env.Development";

                return View(Dept);
               
            }


        }
        [HttpGet]
        public IActionResult Edit(int? id)
        {
            #region Comment
            //if (id is null)
            //    return BadRequest();

            //var department =  _departmentService.GetDeptsById(id.Value);


            //    if (department == null)
            //        return NotFound();


            //    return View( new DepartmentEditViewModel()
            //    {

            //        //Id = department.Id,
            //        Code = department.Code,
            //        Name = department.Name,
            //        Description = department.Description,
            //        CreationDate = department.CreationDate,


            //    });


            #endregion

            if (id is null)
                return BadRequest();

            var Department = _departmentService.GetDeptsById(id.Value);

            if (Department is null)
                return NotFound();

            var Mapped = _mapper.Map<DepartmentDetails, UpdatedDepartmentDTOs>(Department);

            return View(Mapped);


        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([FromRoute]int id , UpdatedDepartmentDTOs UpDepartment)
        {
            #region Comment
            //if (!ModelState.IsValid)
            //    return NotFound();


            //var messageErorr = string.Empty;

            //try
            //{
            //    var MappedVMtoUPDated = new UpdatedDepartmentDTOs()
            //    {
            //        Code = departmentVm.Code,
            //        Name = departmentVm.Name,
            //        Description = departmentVm.Description,
            //        CreationDate = departmentVm.CreationDate,


            //    };

            //    var NumOfColumn = _departmentService.UpdateDepts(MappedVMtoUPDated);

            //    if (NumOfColumn > 0)
            //        return RedirectToAction(nameof(Index));

            //    else
            //        messageErorr = "an Erorr Happen";
            //    return View(MappedVMtoUPDated);

            //}
            //catch (Exception ex)
            //{
            //    _logger.LogError(ex, ex.Message);



            //    messageErorr = _environment.IsDevelopment()?   ex.Message : "not dev";

            //    return View(departmentVm);
            //} 
            #endregion

            if (!ModelState.IsValid)
              return BadRequest();

            var Message = string.Empty;
            
            try
            {

                var Updated = _departmentService.UpdateDepts(UpDepartment);
                if (Updated > 0)
                    return RedirectToAction(nameof(Index));
                else
                    return View(UpDepartment);
            
    }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);

                Message = _environment.IsDevelopment() ? ex.Message : "Not in Dev";

                return View(UpDepartment);
            };






        }
        public IActionResult Details(int? id) 
        {
            if(id is null)
                return BadRequest();

            var department = _departmentService.GetDeptsById(id.Value);

            if (department is null)
                return NotFound();

        return View(department);  
             
        
        }
        [HttpGet]
        public IActionResult Delete(int? id) 
        { 
        
            if (id is null)
                return BadRequest(); 
            
            var departmentDe =_departmentService.GetDeptsById(id.Value);
            if (departmentDe is null)
                return NotFound();

            var passedDepartmentDe = new DeletedDepartmentDTOs()
            {
                Id = departmentDe.Id,
                Code = departmentDe.Code,
                Name = departmentDe.Name,
                Description = departmentDe.Description,
                CreationDate = departmentDe.CreationDate,


            };

            return View(passedDepartmentDe);
        
        }
        ///public IActionResult Delete(DeletedDepartmentDTOs? department) 
        ///{
        ///    if (department is null)
        ///        return NotFound();
        ///    var numofrows = _departmentService.DeleteDepts(department);
        ///    if (numofrows == true)
        ///        return RedirectToAction("Index");
        ///    else
        ///        return View(department); 
        ///}
        [HttpPost]
        public IActionResult Delete(DeletedDepartmentDTOs department) 
        {
           var message = string.Empty;

            try
            {
                if (department is null)
                    return NotFound();
                var mapped = new Department()
                {
                    Id = department.Id,
                    Code = department.Code,
                    Name = department.Name,
                    Description = department.Description,
                    CreationDate = department.CreationDate,
                };
                           
                var deleted = _departmentService.DeleteDepts(mapped);


                if (deleted is { })
                    return RedirectToAction("Index");

                message = "asd";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);

                message = _environment.IsDevelopment() ? ex.Message : "Not in Development";
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

            






        
    }
}
