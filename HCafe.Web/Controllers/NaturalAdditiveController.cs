using Hcafe.Service.Contraxts;
using Hcafe.Service.Dtos.NaturalAdditiveDto;
using Microsoft.AspNetCore.Mvc;

namespace HCafe.Web.Controllers;

[Route("[controller]")]
[Route("[controller]/[action]")]
public class NaturalAdditiveController  : Controller
{
    private readonly INaturalAdditiveService _naturalAdditiveService;

    public NaturalAdditiveController(INaturalAdditiveService naturalAdditiveService)
    {
        _naturalAdditiveService = naturalAdditiveService;
    }
    private bool IsAdmin() => HttpContext.Session.GetString("isAdmin") == "true";

    [HttpGet]
    public async Task<IActionResult> NaturalAdditives(int id) 
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Admin");

        var data = await _naturalAdditiveService.GetAllNaturalAdditiveByProductIdAsync(id);

        ViewBag.ProductId = id;

        return View(data);
    }

    [HttpGet]
    public IActionResult AddNaturalAdditive(int id) // id = ProductId
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Admin");

        var dto = new NaturalAdditiveDto
        {
            ProductId = id
        };

        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddNaturalAdditive(NaturalAdditiveDto dto)
    {
        if (!IsAdmin()) 
            return RedirectToAction("Login", "Admin");
        
        if (ModelState.IsValid)
        {
            await _naturalAdditiveService.AddNaturalAdditiveAsync(dto);
            return RedirectToAction("NaturalAdditives", new { id = dto.ProductId });
        }
        
        return View(dto);
    }

    [HttpGet]
    public async Task<IActionResult> UpdateNaturalAdditive(int id)
    {
        if (!IsAdmin()) return RedirectToAction("Login" , "Admin");

        var dto = await _naturalAdditiveService.GetNaturalAdditiveByIdAsync(id);
        if (dto == null) return NotFound();

        dto.Id = id;
        return View(dto);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateNaturalAdditive(NaturalAdditiveDto dto)
    {
        if (!IsAdmin()) return RedirectToAction("Login" , "Admin");

        if (!ModelState.IsValid)
            return View(dto);

        await _naturalAdditiveService.UpdateNaturalAdditiveAsync(dto);

        return RedirectToAction("NaturalAdditives", new { productId = dto.ProductId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    
    public async Task<IActionResult> DeleteNaturalAdditive(int id, int productId)
    {
        if (!IsAdmin()) 
            return RedirectToAction("Login", "Admin");

        await _naturalAdditiveService.DeleteNaturalAdditiveByIdAsync(id);

        return RedirectToAction("NaturalAdditives", new { id = productId });
    }

 
}