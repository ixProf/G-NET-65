using Microsoft.AspNetCore.Mvc.Rendering;
using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement_PL.Controllers;

[AutoValidateAntiforgeryToken]
public class SessionsController(ISessionService service) : Controller
{
    private const string Folder = "~/Views/Session/";

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct) =>
        View(Folder + "Index.cshtml", await service.GetAllAsync(ct));

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var session = await service.GetByIdAsync(id, ct);
        return session is null ? NotFound() : View(Folder + "Details.cshtml", session);
    }

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken ct)
    {
        await LoadChoicesAsync(true, ct);
        return View(Folder + "Create.cshtml", new CreateSessionViewModel());
    }

    private async Task LoadChoicesAsync(bool includeCategories, CancellationToken ct)
    {
        ViewBag.Trainers = new SelectList(await service.GetTrainersAsync(ct), "Key", "Value");
        if (includeCategories)
            ViewBag.Categories = new SelectList(await service.GetCategoriesAsync(ct), "Key", "Value");
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct)
    {
        if (ModelState.IsValid)
        {
            var error = await service.CreateAsync(model, ct);
            if (error is null)
                return Success("Session created.");
            ModelState.AddModelError("", error);
        }
        await LoadChoicesAsync(true, ct);
        return View(Folder + "Create.cshtml", model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var session = await service.GetForEditAsync(id, ct);
        if (session is null)
            return NotFound();

        await LoadChoicesAsync(false, ct);
        return View(Folder + "Edit.cshtml", session);
    }

    [HttpPost]
    public async Task<IActionResult> Edit([FromRoute] int id, UpdateSessionViewModel model, CancellationToken ct)
    {
        var session = await service.GetForEditAsync(id, ct);
        if (session is null)
            return NotFound();

        if (ModelState.IsValid)
        {
            var error = await service.UpdateAsync(id, model, ct);
            if (error is null)
                return Success("Session updated.");
            ModelState.AddModelError("", error);
        }
        await LoadChoicesAsync(false, ct);
        return View(Folder + "Edit.cshtml", model);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var session = await service.GetByIdAsync(id, ct);
        return session is null ? NotFound() : View(Folder + "Delete.cshtml", session);
    }

    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed([FromRoute] int id, CancellationToken ct)
    {
        var error = await service.DeleteAsync(id, ct);
        if (error is null)
            return Success("Session deleted.");

        TempData["ErrorMessage"] = error;
        return RedirectToAction(nameof(Index));
    }

    private IActionResult Success(string message)
    {
        TempData["SuccessMessage"] = message;
        return RedirectToAction(nameof(Index));
    }
}
