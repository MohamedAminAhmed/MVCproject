
using AutoMapper;
using Demo.BLL.Interfaces;
using Demo.BLL.Repositories;
using Demo.DAL.Models;
using Demo.PL.helpers;
using Demo.PL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using System.Collections.Generic;

namespace Demo.PL.Controllers
{
	[Authorize]
	public class EmployeeController : Controller
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IMapper _mapper;

        public  EmployeeController (IEmployeeRepository employeeRepository,IMapper  mapper)
        {
            _employeeRepository = employeeRepository;
           _mapper = mapper;
        }
        public IActionResult Index(string SearchValue)
        {
            IEnumerable<Employee> Employees;
            if (string.IsNullOrEmpty(SearchValue))
            {
                Employees = _employeeRepository.GetAll();
            }
            else
            {
                Employees = _employeeRepository.GetEmployeesByName(SearchValue);
            }
            
           
            var mapedEMP = _mapper.Map<IEnumerable<Employee>,IEnumerable<EmployeeViewModel>>(Employees);
            return View(mapedEMP);
           
           
        }
        [HttpGet]
        public IActionResult Create()
        {

            return View();
        }
        [HttpPost]
        public IActionResult Create(EmployeeViewModel employeeVM)
        {
            if (ModelState.IsValid) //Server side validation
            {
                employeeVM.ImageName = DecomentSettingcs.Upload(employeeVM.Image, "Image");
                var employee=_mapper.Map<EmployeeViewModel,Employee>(employeeVM);
                _employeeRepository.Add(employee);
                return RedirectToAction(nameof(Index));
            }
            else

                return View(employeeVM);
        }
		[HttpGet]
		public IActionResult Details(int? id, string ViewName = "Details")
        {
            if (id == null)
                return BadRequest();

            var Employee =_employeeRepository.GetbyId(id.Value);

            if (Employee is null)
                return NotFound();

            var MappedEmp = _mapper.Map< Employee, EmployeeViewModel >(Employee);

            return View(ViewName, MappedEmp);

        }
        [HttpGet]
        public IActionResult Edit(int? id)
        {
            //if (id == null)
            //    return BadRequest();
            //var departement = _departementRepository.GetById(id.Value);
            //if (departement is null)
            //    return NotFound();
            //return View(departement);
            return Details(id, "Edit");

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(EmployeeViewModel employeeVM, [FromRoute] int id)

        {
            if (id != employeeVM.Id)
                return BadRequest();
            if (ModelState.IsValid)
            {
                try
                {
                    if (employeeVM.Image != null)
                        employeeVM.ImageName = DecomentSettingcs.Upload(employeeVM.Image, "Image");
                    var MapedEmploye = _mapper.Map<EmployeeViewModel, Employee>(employeeVM);
                    _employeeRepository.Update(MapedEmploye);
                    return RedirectToAction(nameof(Index));
                    
                }
                catch (System.Exception ex)
                {
                    //log Exception
                    //Form
                    ModelState.AddModelError(string.Empty, ex.Message);
                }

            }


            return View(employeeVM);
        }




        public IActionResult Delete(int? id)
        {
            return Details(id, "Delete");
        }

        [HttpPost]
        public IActionResult Delete(EmployeeViewModel employeeVM, [FromRoute] int id)
        {

            if (id !=  employeeVM.Id)
                return BadRequest();


            try
            {
                var mappedEMP = _mapper.Map<EmployeeViewModel, Employee>(employeeVM);
                _employeeRepository.Delete(mappedEMP);
                return RedirectToAction(nameof(Index));
                if(employeeVM.Image != null)
                DecomentSettingcs.Delete(employeeVM.ImageName, "Image");

            }
            catch (System.Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(employeeVM);
            }
        }
    }
}
