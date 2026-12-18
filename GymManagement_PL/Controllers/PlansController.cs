using GymManagement.BLL.Services.Interfaces;
using GymManagement.DAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement_PL.Controllers;

public class PlansController : Controller
{
    private readonly IPlanService _planService;

    public PlansController(IPlanService planService)
    {
        _planService = planService;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var plans = await _planService.GetAllAsync(ct);
        return View(plans);
    }

    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var plan = await _planService.GetByIdAsync(id, ct);
        return plan is null ? RedirectToAction(nameof(Index)) : View(plan);
    }

    [HttpGet]
    public IActionResult Create() => View("Details", new Plan { Name = "", Description = "" });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [FromForm, Bind("Name,Description,DurationDays,Price")] Plan plan, CancellationToken ct)
    {
        if (!ModelState.ContainsKey(nameof(Plan.Price)))
            ModelState.AddModelError(nameof(Plan.Price), "Price is required.");

        if (ModelState.IsValid)
        {
            if (await _planService.AddAsync(plan, ct))
            {
                TempData["SuccessMessage"] = "Plan created.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "Check the name, description, duration and price.");
        }

        return View("Details", plan);
    }

    [HttpGet]
    public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken ct)
    {
        var plan = await _planService.GetByIdAsync(id, ct);
        return plan is null ? RedirectToAction(nameof(Index)) : View("Details", plan);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        [FromRoute] int id,
        [FromForm, Bind("Name,Description,DurationDays,Price")] Plan plan,
        CancellationToken ct)
    {
        if (!ModelState.ContainsKey(nameof(Plan.Price)))
            ModelState.AddModelError(nameof(Plan.Price), "Price is required.");

        plan.Id = id;
        if (ModelState.IsValid)
        {
            if (await _planService.UpdateAsync(plan, ct))
            {
                TempData["SuccessMessage"] = "Plan saved.";
                return RedirectToAction(nameof(Index));
            }
            if (await _planService.GetByIdAsync(id, ct) is null)
                return NotFound();

            ModelState.AddModelError(string.Empty, "Could not save the plan. Check the field limits and ensure there are no active memberships.");
        }

        return View("Details", plan);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Activate([FromRoute] int id, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return BadRequest();

        if (await _planService.ToggleStatusAsync(id, ct))
            TempData["SuccessMessage"] = "Plan status changed.";
        else if (await _planService.GetByIdAsync(id, ct) is null)
            return NotFound();
        else
            TempData["ErrorMessage"] = "A plan with active memberships cannot be deactivated.";

        return RedirectToAction(nameof(Index));
    }
}
