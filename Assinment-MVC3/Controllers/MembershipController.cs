using Assinment_MVC3.Models;
using Assinment_MVC3.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Assinment_MVC3.Controllers
{
    [Authorize]
    public class MembershipController : Controller
    {
        private readonly IMembershipService _memberships;

        public MembershipController(IMembershipService memberships)
        {
            _memberships = memberships;
        }

        public async Task<IActionResult> Index()
        {
            var rows = await _memberships.GetAllAsync();
            return View(rows);
        }

        public async Task<IActionResult> Create()
        {
            await SetListsAsync();
            return View(new CreateMembershipViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMembershipViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await SetListsAsync();
                return View(model);
            }

            var result = await _memberships.CreateAsync(model);
            if (result.Error is not null)
            {
                ModelState.AddModelError(string.Empty, result.Error);
                await SetListsAsync();
                return View(model);
            }

            TempData["SuccessMessage"] = result.Success;
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var result = await _memberships.CancelAsync(id);
            if (result.NotFound)
            {
                TempData["ErrorMessage"] = "Membership was not found.";
            }
            else if (result.Error is not null)
            {
                TempData["ErrorMessage"] = result.Error;
            }
            else
            {
                TempData["SuccessMessage"] = result.Success;
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task SetListsAsync()
        {
            ViewBag.Members = new SelectList(await _memberships.GetAvailableMembersAsync(), "Id", "Name");
            ViewBag.Plans = new SelectList(await _memberships.GetActivePlansAsync(), "Id", "Name");
        }
    }
}
