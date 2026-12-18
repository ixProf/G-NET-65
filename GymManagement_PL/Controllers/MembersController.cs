using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement_PL.Controllers;

public class MembersController(IMemberService memberService) : Controller
{
    private const string CreateView = "~/Views/Member/CreateMember.cshtml";

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        return View("~/Views/Member/Index.cshtml", await memberService.GetAllAsync(ct));
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(CreateView, memberService.PrepareCreate());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken ct)
    {
        if (ModelState.IsValid)
        {
            var errors = await memberService.CreateAsync(model, ct);
            foreach (var error in errors)
                ModelState.AddModelError(error.MemberNames.FirstOrDefault() ?? string.Empty,
                    error.ErrorMessage ?? "Unable to create member.");

            if (ModelState.IsValid)
            {
                TempData["SuccessMessage"] = "Member Created Successfully";
                return RedirectToAction(nameof(Index));
            }
        }

        return View(CreateView, model);
    }
}
