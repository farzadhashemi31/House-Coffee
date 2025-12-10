using Hcafe.Service.Contraxts;
using Hcafe.Service.Dtos.ArtificialAdditiveDto;
using Microsoft.AspNetCore.Mvc;

namespace HCafe.Web.Controllers;

[Route("[controller]/[action]")]
public class ArtificialAdditiveController : Controller
{
  private readonly IArtificialAdditiveServices _artificialAdditiveServices; 
  private readonly IWebHostEnvironment _env;

  public ArtificialAdditiveController(IArtificialAdditiveServices artificialAdditiveServices, IWebHostEnvironment env)
  {
    _artificialAdditiveServices = artificialAdditiveServices;
    _env = env;
  }
  private bool IsAdmin() => HttpContext.Session.GetString("isAdmin") == "true";

    public async Task<IActionResult> ArtificialAdditives(int id)
    {
      if (!IsAdmin()) return RedirectToAction("Login", "Admin");

      ViewBag.ProductId = id;
      var data = await _artificialAdditiveServices.GetAllArtificialAdditiveByProductIdAsync(id); // فقط id بده
      return View(data);
    }
    [HttpGet]
    public IActionResult AddArtificialAdditive(int id)
    {   
      if (!IsAdmin()) return RedirectToAction("Login" , "Admin");
      ViewBag.ProductId = id;

      var dto = new ArtificialAdditiveDto
      {
        ProductId = id
      };

     return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddArtificialAdditive(ArtificialAdditiveDto dto)
    {   
      if (!IsAdmin()) return RedirectToAction("Login" , "Admin");

      if (ModelState.IsValid)
      {
        await _artificialAdditiveServices.AddArtificialAdditiveAsync(dto);
        return RedirectToAction("ArtificialAdditives", new { id = dto.ProductId });
      }
      
      return View(dto);
    }

    [HttpGet]
    public async Task<IActionResult> UpdateArtificialAdditive(int id)
    {
     if (!IsAdmin()) return RedirectToAction("Login" , "Admin");

     var dto = await _artificialAdditiveServices.GetArtificialAdditiveByIdAsync(id);
     if (dto == null) return NotFound();
     
      dto.Id = id;
      return View(dto);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateArtificialAdditive(ArtificialAdditiveDto dto)
    {
        if (!IsAdmin()) return RedirectToAction("Login" , "Admin");

      if (!ModelState.IsValid)
         return View(dto);

      await _artificialAdditiveServices.UpdateArtificialAdditiveAsync(dto);

      return RedirectToAction("ArtificialAdditives", new { productId = dto.ProductId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteArtificialAdditive(int id, int productId)
    {
      if (!IsAdmin())
        return RedirectToAction("Login", "Admin");

      await _artificialAdditiveServices.DeleteArtificialAdditiveAsync(id);

      return RedirectToAction("ArtificialAdditives", new { id = productId });
    }

   
}