using Microsoft.AspNetCore.Mvc;
using APS_Final.Application.Interfaces;
using APS_Final.Application.ViewModels;
using System.Threading.Tasks;
using Mapster;

namespace APS_Final.Web.Controllers
{
    public class MarcaController : Controller
    {
        private readonly IMarcaService _marcaService;

        public MarcaController(IMarcaService marcaService)
        {
            _marcaService = marcaService;
        }

        // GET: Marca
        public async Task<IActionResult> Index()
        {
            var marcas = await _marcaService.GetAllAsync();
            return View(marcas);
        }
        
        // GET: Marca/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Marca/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MarcaCreateViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                await _marcaService.CreateAsync(viewModel);
                return RedirectToAction(nameof(Index));
            }
            return View(viewModel);
        }

        // GET: Marca/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var marcaViewModel = await _marcaService.GetByIdAsync(id);
            if (marcaViewModel == null)
            {
                return NotFound();
            }
            // O Mapster mapeará MarcaViewModel para MarcaCreateViewModel, 
            // incluindo agora o campo Id.
            var editViewModel = marcaViewModel.Adapt<MarcaCreateViewModel>(); 
            return View(editViewModel);
        }

        // POST: Marca/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MarcaCreateViewModel viewModel)
        {
            if (id <= 0) return NotFound();
            
            if (ModelState.IsValid)
            {
                await _marcaService.UpdateAsync(id, viewModel);
                return RedirectToAction(nameof(Index));
            }
            return View(viewModel);
        }

        // GET: Marca/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var marca = await _marcaService.GetByIdAsync(id);
            if (marca == null)
            {
                return NotFound();
            }
            return View(marca);
        }

        // POST: Marca/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _marcaService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        // GET: Marca/Search?query=... (Endpoint para a busca AJAX, embora Marca seja menos crítico para AJAX)
        [HttpGet]
        public async Task<IActionResult> Search(string query)
        {
            var marcas = await _marcaService.SearchAsync(query);
            // Retorna apenas a View Parcial com os resultados
            return PartialView("_MarcaListPartial", marcas);
        }
    }
}