using Assinment_MVC3.Models;
using Assinment_MVC3.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Assinment_MVC3.Controllers
{
    [Authorize]
    public class SessionController : Controller
    {
        private readonly ISessionService _sessions;
        private readonly ITrainerService _trainers;

        public SessionController(ISessionService sessions, ITrainerService trainers)
        {
            _sessions = sessions;
            _trainers = trainers;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _sessions.GetAllAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
            {
                return Missing("Session was not found.");
            }

            var session = await _sessions.GetDetailsAsync(id);
            if (session is null)
            {
                return Missing("Session was not found.");
            }

            return View(session);
        }

        public async Task<IActionResult> Create()
        {
            await SetTrainersAsync(null);
            return View(new SessionFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SessionFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await SetTrainersAsync(model.TrainerId);
                return View(model);
            }

            var result = await _sessions.CreateAsync(model);
            if (result.Error is not null)
            {
                ModelState.AddModelError(string.Empty, result.Error);
                await SetTrainersAsync(model.TrainerId);
                return View(model);
            }

            TempData["SuccessMessage"] = result.Success;
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0)
            {
                return Missing("Session was not found.");
            }

            var details = await _sessions.GetDetailsAsync(id);
            if (details is null)
            {
                return Missing("Session was not found.");
            }

            if (!details.CanEdit)
            {
                TempData["ErrorMessage"] = "Only sessions that haven't started yet can be changed.";
                return RedirectToAction(nameof(Index));
            }

            var model = await _sessions.GetForEditAsync(id);
            await SetTrainersAsync(model?.TrainerId);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SessionFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await SetTrainersAsync(model.TrainerId);
                return View(model);
            }

            var result = await _sessions.UpdateAsync(id, model);
            if (result.NotFound)
            {
                return Missing("Session was not found.");
            }

            if (result.Error is not null)
            {
                ModelState.AddModelError(string.Empty, result.Error);
                await SetTrainersAsync(model.TrainerId);
                return View(model);
            }

            TempData["SuccessMessage"] = result.Success;
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                return Missing("Session was not found.");
            }

            var session = await _sessions.GetDetailsAsync(id);
            if (session is null)
            {
                return Missing("Session was not found.");
            }

            return View(session);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _sessions.DeleteAsync(id);
            if (result.NotFound)
            {
                return Missing("Session was not found.");
            }

            if (result.Error is not null)
            {
                TempData["ErrorMessage"] = result.Error;
                return RedirectToAction(nameof(Delete), new { id });
            }

            TempData["SuccessMessage"] = result.Success;
            return RedirectToAction(nameof(Index));
        }

        private async Task SetTrainersAsync(int? selectedId)
        {
            ViewBag.Trainers = new SelectList(await _trainers.GetAllAsync(), "Id", "Name", selectedId);
        }

        private IActionResult Missing(string message)
        {
            TempData["ErrorMessage"] = message;
            return RedirectToAction(nameof(Index));
        }
    }
}
