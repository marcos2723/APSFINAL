using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using APS_Final.Application.Interfaces;
using APS_Final.Application.ViewModels;
using Mapster;

namespace APS_Final.Web.Controllers
{
    public class ModeloController : Controller
    {
        private readonly IModeloService _modeloService;
        private readonly IMarcaService _marcaService;

        public ModeloController(IModeloService modeloService, IMarcaService marcaService)
        {
            _modeloService = modeloService;
            _marcaService = marcaService;
        }

        // GET: Modelo/Index
        public async Task<IActionResult> Index()
        {
            var modelos = await _modeloService.GetAllAsync();
            return View(modelos);
        }

        // GET: Modelo/Create
        public async Task<IActionResult> Create()
        {
            await PopulateMarcasDropdown();
            return View();
        }

        // POST: Modelo/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ModeloCreateViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                await _modeloService.CreateAsync(viewModel);
                return RedirectToAction(nameof(Index));
            }
            await PopulateMarcasDropdown();
            return View(viewModel);
        }
        
        // GET: Modelo/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var modeloViewModel = await _modeloService.GetByIdAsync(id);
            if (modeloViewModel == null)
            {
                return NotFound();
            }
            await PopulateMarcasDropdown();
            var editViewModel = modeloViewModel.Adapt<ModeloCreateViewModel>(); 
            return View(editViewModel);
        }

        // POST: Modelo/Edit/5 ⭐️ MÉTODO DE EDIÇÃO FINALIZADO
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ModeloCreateViewModel viewModel)
        {
            if (id <= 0) return NotFound();
            
            if (ModelState.IsValid)
            {
                await _modeloService.UpdateAsync(id, viewModel);
                return RedirectToAction(nameof(Index));
            }
            await PopulateMarcasDropdown();
            return View(viewModel);
        }

        // GET: Modelo/Delete/5 ⭐️ MÉTODO DELETE (GET) CONFIGURADO
        public async Task<IActionResult> Delete(int id)
        {
            var modelo = await _modeloService.GetByIdAsync(id);
            if (modelo == null)
            {
                return NotFound();
            }
            // A view 'Delete.cshtml' espera receber o ModeloViewModel
            return View(modelo);
        }

        // POST: Modelo/Delete/5 ⭐️ MÉTODO DELETE (POST) CONFIGURADO
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _modeloService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        // GET: Modelo/Search?query=... 
        [HttpGet]
        public async Task<IActionResult> Search(string query)
        {
            var modelos = await _modeloService.SearchAsync(query);
            return PartialView("_ModelosListPartial", modelos);
        }
        
        // Método auxiliar para carregar as Marcas para o Dropdown (SelectListItem)
        private async Task PopulateMarcasDropdown()
        {
            var marcas = await _marcaService.GetAllAsync();
            ViewBag.Marcas = new SelectList(marcas, "Id", "Nome");
        }
    }
}