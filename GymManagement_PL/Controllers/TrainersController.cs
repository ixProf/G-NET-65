using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement_PL.Controllers;

[AutoValidateAntiforgeryToken]
public class TrainersController(ITrainerService service) : Controller
{
    private const string Folder = "~/Views/Trainer/";

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct) =>
        View(Folder + "Index.cshtml", await service.GetAllAsync(ct));

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var trainer = await service.GetByIdAsync(id, ct);
        return trainer is null ? NotFound() : View(Folder + "Details.cshtml", trainer);
    }

    [HttpGet]
    public IActionResult Create() => View(Folder + "Create.cshtml", new CreateTrainerViewModel());

    [HttpPost]
    public async Task<IActionResult> Create(CreateTrainerViewModel model, CancellationToken ct)
    {
        if (ModelState.IsValid)
        {
            var error = await service.CreateAsync(model, ct);
            if (error is null)
                return Success("Trainer created.");
            ModelState.AddModelError("", error);
        }
        return View(Folder + "Create.cshtml", model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var trainer = await service.GetByIdAsync(id, ct);
        if (trainer is null)
            return NotFound();

        ViewData["TrainerName"] = trainer.Name;
        return View(Folder + "Edit.cshtml", trainer);
    }

    [HttpPost]
    public async Task<IActionResult> Edit([FromRoute] int id, UpdateTrainerViewModel model, CancellationToken ct)
    {
        var trainer = await service.GetByIdAsync(id, ct);
        if (trainer is null)
            return NotFound();

        if (ModelState.IsValid)
        {
            var error = await service.UpdateAsync(id, model, ct);
            if (error is null)
                return Success("Trainer updated.");
            ModelState.AddModelError("", error);
        }
        ViewData["TrainerName"] = trainer.Name;
        return View(Folder + "Edit.cshtml", model);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var trainer = await service.GetByIdAsync(id, ct);
        return trainer is null ? NotFound() : View(Folder + "Delete.cshtml", trainer);
    }

    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed([FromRoute] int id, CancellationToken ct)
    {
        var error = await service.DeleteAsync(id, ct);
        if (error is null)
            return Success("Trainer deleted.");

        TempData["ErrorMessage"] = error;
        return RedirectToAction(nameof(Index));
    }

    private IActionResult Success(string message)
    {
        TempData["SuccessMessage"] = message;
        return RedirectToAction(nameof(Index));
    }
}
