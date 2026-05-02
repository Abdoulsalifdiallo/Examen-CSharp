using Microsoft.AspNetCore.Mvc;
using GRH_Examen.Services;
using GRH_Examen.ViewModels;
using GRH_Examen.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRH_Examen.Controllers
{
    public class EmployeController : Controller
    {
        private readonly IEmployeService _employeService;
        private readonly ApplicationDbContext _context;

        public EmployeController(IEmployeService employeService, ApplicationDbContext context)
        {
            _employeService = employeService;
            _context = context;
        }

        // GET: Employe
        public async Task<IActionResult> Index(int page = 1, int pageSize = 10)
        {
            var employes = await _employeService.GetAllEmployesAsync();
            var viewModels = employes.Select(EmployeViewModel.FromEntity).ToList();

            var paginatedList = viewModels.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)viewModels.Count / pageSize);

            return View(paginatedList);
        }

        // GET: Employe/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var employe = await _employeService.GetEmployeByIdAsync(id);
            if (employe == null)
            {
                return NotFound();
            }

            var viewModel = EmployeViewModel.FromEntity(employe);
            return View(viewModel);
        }

        // GET: Employe/Create
        public IActionResult Create()
        {
            ViewBag.Departements = new SelectList(_context.Departements, "Id", "Nom");
            ViewBag.Postes = new SelectList(_context.Postes, "Id", "Intitule");
            return View();
        }

        // POST: Employe/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmployeViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var employe = viewModel.ToEntity();
                var result = await _employeService.CreateEmployeAsync(employe);
                if (result.Success)
                {
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", result.ErrorMessage);
            }

            ViewBag.Departements = new SelectList(_context.Departements, "Id", "Nom");
            ViewBag.Postes = new SelectList(_context.Postes, "Id", "Intitule");
            return View(viewModel);
        }

        // GET: Employe/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var employe = await _employeService.GetEmployeByIdAsync(id);
            if (employe == null)
            {
                return NotFound();
            }

            var viewModel = EmployeViewModel.FromEntity(employe);
            ViewBag.Departements = new SelectList(_context.Departements, "Id", "Nom");
            ViewBag.Postes = new SelectList(_context.Postes, "Id", "Intitule");
            return View(viewModel);
        }

        // POST: Employe/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EmployeViewModel viewModel)
        {
            if (id != viewModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var employe = viewModel.ToEntity();
                var result = await _employeService.UpdateEmployeAsync(employe);
                if (result.Success)
                {
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", result.ErrorMessage);
            }

            ViewBag.Departements = new SelectList(_context.Departements, "Id", "Nom");
            ViewBag.Postes = new SelectList(_context.Postes, "Id", "Intitule");
            return View(viewModel);
        }

        // GET: Employe/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var employe = await _employeService.GetEmployeByIdAsync(id);
            if (employe == null)
            {
                return NotFound();
            }

            var viewModel = EmployeViewModel.FromEntity(employe);
            return View(viewModel);
        }

        // POST: Employe/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _employeService.DeleteEmployeAsync(id);
            if (result.Success)
            {
                return RedirectToAction(nameof(Index));
            }

            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        // GET: Employe/AjouterContrat/5
        public async Task<IActionResult> AjouterContrat(int id)
        {
            var employe = await _employeService.GetEmployeByIdAsync(id);
            if (employe == null)
            {
                return NotFound();
            }

            ViewBag.Employe = EmployeViewModel.FromEntity(employe);
            ViewBag.Postes = new SelectList(_context.Postes, "Id", "Intitule");
            return View(new Contrat { EmployeId = id });
        }

        // POST: Employe/AjouterContrat
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AjouterContrat(Contrat contrat)
        {
            var result = await _employeService.AjouterContratAsync(contrat.EmployeId, contrat);
            if (result.Success)
            {
                return RedirectToAction(nameof(Details), new { id = contrat.EmployeId });
            }

            ModelState.AddModelError("", result.ErrorMessage);
            var employe = await _employeService.GetEmployeByIdAsync(contrat.EmployeId);
            ViewBag.Employe = EmployeViewModel.FromEntity(employe);
            ViewBag.Postes = new SelectList(_context.Postes, "Id", "Intitule");
            return View(contrat);
        }
    }
}