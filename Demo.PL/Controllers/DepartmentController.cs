using Demo.BLL.Interfaces;
using Demo.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Demo.PL.Controllers
{
	[Authorize]
	public class DepartmentController : Controller
    {
        private readonly IDepartementRepository _departementRepository;
        public DepartmentController(IDepartementRepository departementRepository)
        {
            _departementRepository = departementRepository;
        }

        public IActionResult Index()
        {
            var departement = _departementRepository.GetAll();
            return View(departement);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Departement department)
        {
            if (ModelState.IsValid) //Server side validation
            {
                _departementRepository.Add(department);
                return RedirectToAction(nameof(Index));
            }
            else
            {
                return View(department);
            }

        }
        public IActionResult Details(int? id, string ViewName = "Details")
        {
            if (id == null)
                return BadRequest();

            var department = _departementRepository.GetbyId(id.Value);

            if (department is null)
                return NotFound();

            return View(ViewName, department);
        }
        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (id == null)
                return BadRequest();

            var departement = _departementRepository.GetbyId(id.Value);
            if (departement is null)
                return NotFound();


            return View(departement);
           // return Details(id, "Edit");

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Departement departement, [FromRoute] int id)

        {
            if (id != departement.Id)
                return BadRequest();
            if (ModelState.IsValid)
            {
                try
                {
                    _departementRepository.Update(departement);
                    return RedirectToAction(nameof(Index));
                }
                catch (System.Exception ex)
                {
                    //log Exception
                    //Form
                    ModelState.AddModelError(string.Empty, ex.Message);
                }

            }


            return View(departement);
        }

        public IActionResult Delete(int? id)
        {
            return Details(id, "Delete");
        }

        [HttpPost]
        public IActionResult Delete(Departement departement, [FromRoute] int id)
        {

            if (id != departement.Id) 
                 return BadRequest();


            try
            {
                _departementRepository.Delete(departement);
                return RedirectToAction(nameof(Index));

            }
            catch (System.Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(departement);
            }
        }
    }   
}
