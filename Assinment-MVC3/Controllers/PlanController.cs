using Assinment_MVC3.Models;
using Assinment_MVC3.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Assinment_MVC3.Controllers
{
    [Authorize]
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        public async Task<IActionResult> Index()
        {
            var plans = await _planService.GetAllAsync();
            return View(plans);
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            SetEditPageData();

            var result = await _planService.GetForEditAsync(id);
            if (result.NotFound)
            {
                return NotFound();
            }

            if (result.Error is not null)
            {
                TempData["ErrorMessage"] = result.Error;
                return RedirectToAction(nameof(Index));
            }

            return View(result.Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel model)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            SetEditPageData();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _planService.UpdateAsync(id, model);
            if (result.NotFound)
            {
                return NotFound();
            }

            if (result.Error is not null)
            {
                TempData["ErrorMessage"] = result.Error;
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = result.Success;
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            var result = await _planService.ToggleStatusAsync(id);
            if (result.NotFound)
            {
                return NotFound();
            }

            if (result.Error is not null)
            {
                TempData["ErrorMessage"] = result.Error;
            }
            else
            {
                TempData["SuccessMessage"] = result.Success;
            }

            return RedirectToAction(nameof(Index));
        }

        private void SetEditPageData()
        {
            ViewData["Title"] = "Edit plan";
            ViewBag.MaxDays = 365;
        }
    }
}
