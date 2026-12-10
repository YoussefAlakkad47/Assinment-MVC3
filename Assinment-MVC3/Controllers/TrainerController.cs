using Assinment_MVC3.Models;
using Assinment_MVC3.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Assinment_MVC3.Controllers
{
    [Authorize]
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainers;

        public TrainerController(ITrainerService trainers)
        {
            _trainers = trainers;
        }

        public async Task<IActionResult> Index()
        {
            var trainers = await _trainers.GetAllAsync();
            return View(trainers);
        }

        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
            {
                return Missing("Trainer was not found.");
            }

            var trainer = await _trainers.GetDetailsAsync(id);
            if (trainer is null)
            {
                return Missing("Trainer was not found.");
            }

            return View(trainer);
        }

        public IActionResult Create()
        {
            return View(new CreateTrainerViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTrainerViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _trainers.CreateAsync(model);
            if (result.Error is not null)
            {
                ModelState.AddModelError(string.Empty, result.Error);
                return View(model);
            }

            TempData["SuccessMessage"] = result.Success;
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0)
            {
                return Missing("Trainer was not found.");
            }

            var model = await _trainers.GetForEditAsync(id);
            if (model is null)
            {
                return Missing("Trainer was not found.");
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateTrainerViewModel model)
        {
            if (id <= 0)
            {
                return Missing("Trainer was not found.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _trainers.UpdateAsync(id, model);
            if (result.NotFound)
            {
                return Missing("Trainer was not found.");
            }

            if (result.Error is not null)
            {
                ModelState.AddModelError(string.Empty, result.Error);
                return View(model);
            }

            TempData["SuccessMessage"] = result.Success;
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                return Missing("Trainer was not found.");
            }

            var model = await _trainers.GetForDeleteAsync(id);
            if (model is null)
            {
                return Missing("Trainer was not found.");
            }

            return View(model);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (id <= 0)
            {
                return Missing("Trainer was not found.");
            }

            var result = await _trainers.DeleteAsync(id);
            if (result.NotFound)
            {
                return Missing("Trainer was not found.");
            }

            if (result.Error is not null)
            {
                TempData["ErrorMessage"] = result.Error;
                return RedirectToAction(nameof(Delete), new { id });
            }

            TempData["SuccessMessage"] = result.Success;
            return RedirectToAction(nameof(Index));
        }

        private IActionResult Missing(string message)
        {
            TempData["ErrorMessage"] = message;
            return RedirectToAction(nameof(Index));
        }
    }
}
