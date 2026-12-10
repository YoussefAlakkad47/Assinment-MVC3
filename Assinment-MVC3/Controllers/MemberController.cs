using Assinment_MVC3.Models;
using Assinment_MVC3.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Assinment_MVC3.Controllers
{
    [Authorize]
    public class MemberController : Controller
    {
        private readonly IMemberService _members;
        private readonly IAttachmentService _attachments;

        public MemberController(IMemberService members, IAttachmentService attachments)
        {
            _members = members;
            _attachments = attachments;
        }

        public async Task<IActionResult> Index()
        {
            var members = await _members.GetAllAsync();
            return View(members);
        }

        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
            {
                return Missing("Member was not found.");
            }

            var member = await _members.GetDetailsAsync(id);
            if (member is null)
            {
                return Missing("Member was not found.");
            }

            return View(member);
        }

        public IActionResult Picture(string name)
        {
            var file = _attachments.GetFile(name, AttachmentFolders.Members);
            if (file is null)
            {
                return NotFound();
            }

            return File(file.Value.Stream, file.Value.ContentType);
        }

        public IActionResult Create()
        {
            return View(new CreateMemberViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMemberViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _members.CreateAsync(model);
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
                return Missing("Member was not found.");
            }

            var model = await _members.GetForEditAsync(id);
            if (model is null)
            {
                return Missing("Member was not found.");
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateMemberViewModel model)
        {
            if (id <= 0)
            {
                return Missing("Member was not found.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _members.UpdateAsync(id, model);
            if (result.NotFound)
            {
                return Missing("Member was not found.");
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
                return Missing("Member was not found.");
            }

            var model = await _members.GetForDeleteAsync(id);
            if (model is null)
            {
                return Missing("Member was not found.");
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
                return Missing("Member was not found.");
            }

            var result = await _members.DeleteAsync(id);
            if (result.NotFound)
            {
                return Missing("Member was not found.");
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
