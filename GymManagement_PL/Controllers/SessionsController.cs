using Microsoft.AspNetCore.Mvc.Rendering;
using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement_PL.Controllers;

public class SessionsController(ISessionService service) : Controller
{
    private const string Folder = "~/Views/Session/";

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct) =>
        View(Folder + "Index.cshtml", await service.GetAllAsync(ct));

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var result = await service.GetByIdAsync(id, ct);
        return result.IsFailure ? NotFound() : View(Folder + "Details.cshtml", result.Value);
    }

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken ct)
    {
        await LoadChoicesAsync(true, ct);
        var now = DateTime.UtcNow;
        return View(Folder + "Create.cshtml", new CreateSessionViewModel
        {
            StartDate = TimeZoneInfo.ConvertTimeFromUtc(now, SessionViewModel.GymTimeZone),
            EndDate = TimeZoneInfo.ConvertTimeFromUtc(now.AddHours(1), SessionViewModel.GymTimeZone)
        });
    }

    private async Task LoadChoicesAsync(bool includeCategories, CancellationToken ct)
    {
        ViewBag.Trainers = new SelectList(await service.GetTrainersAsync(ct), "Key", "Value");
        if (includeCategories)
            ViewBag.Categories = new SelectList(await service.GetCategoriesAsync(ct), "Key", "Value");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct)
    {
        if (ModelState.IsValid)
        {
            var result = await service.CreateAsync(model, ct);
            if (result.IsSuccess)
                return Success("Session created.");
            ModelState.AddModelError(string.Empty, result.Error!);
        }
        await LoadChoicesAsync(true, ct);
        return View(Folder + "Create.cshtml", model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken ct)
    {
        var result = await service.GetForEditAsync(id, ct);
        if (result.IsFailure)
            return NotFound();

        await LoadChoicesAsync(false, ct);
        return View(Folder + "Edit.cshtml", result.Value);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromRoute] int id, UpdateSessionViewModel model, CancellationToken ct)
    {
        if (id <= 0)
            return NotFound();

        if (ModelState.IsValid)
        {
            var result = await service.UpdateAsync(id, model, ct);
            if (result.IsNotFound)
                return NotFound();
            if (result.IsSuccess)
                return Success("Session updated.");

            ModelState.AddModelError(string.Empty, result.Error!);
        }
        else if ((await service.GetForEditAsync(id, ct)).IsNotFound)
        {
            return NotFound();
        }

        await LoadChoicesAsync(false, ct);
        return View(Folder + "Edit.cshtml", model);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await service.GetByIdAsync(id, ct);
        return result.IsFailure ? NotFound() : View(Folder + "Delete.cshtml", result.Value);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed([FromRoute] int id, CancellationToken ct)
    {
        var result = await service.DeleteAsync(id, ct);
        if (result.IsSuccess)
            return Success("Session deleted.");

        TempData["ErrorMessage"] = result.Error;
        return RedirectToAction(nameof(Index));
    }

    private IActionResult Success(string message)
    {
        TempData["SuccessMessage"] = message;
        return RedirectToAction(nameof(Index));
    }
}
