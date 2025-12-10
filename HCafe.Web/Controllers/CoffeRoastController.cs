using Hcafe.Service.Contraxts;
using Hcafe.Service.Dtos.CoffeeRoastDtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HCafe.Web.Controllers;
[Route("[controller]/[action]")]
public class CoffeRoastController (ICoffeeRoastServices _coffeeRoastServices , IWebHostEnvironment _env) : Controller
{
    private bool IsAdmin() => HttpContext.Session.GetString("isAdmin") == "true";

public async Task<IActionResult> CoffeeRoasts(int productId)
{
    if (!IsAdmin()) return RedirectToAction("Login" , "Admin");

    var data = await _coffeeRoastServices.GetCoffeeRoastsByProductDetailIdAsync(productId);
    ViewBag.ProductId = productId;

    return View(data);
}

[HttpGet]
public IActionResult AddCoffeeRoast(int productId)
{
    if (!IsAdmin()) return RedirectToAction("Login" , "Admin");

    ViewBag.ProductId = productId;
    var dto = new CoffeeRoastDto
    {
        ProductId = productId
    };
    

    return View(dto);
}

[HttpPost]
public async Task<IActionResult> AddCoffeeRoast(CoffeeRoastDto dto)
{
    if (!IsAdmin()) return RedirectToAction("Login", "Admin");
    
    System.Diagnostics.Debug.WriteLine($"File: {(dto.ImageFile?.FileName ?? "null")} - Size: {dto.ImageFile?.Length}");

    if (dto.ImageFile == null || dto.ImageFile.Length == 0)
    {
        ModelState.AddModelError("ImageFile", "لطفاً یک عکس انتخاب کنید.");
        ViewBag.ProductId = dto.ProductId;
        return View(dto);
    }

    var fileName = Guid.NewGuid() + Path.GetExtension(dto.ImageFile.FileName);
    var folder = Path.Combine(_env.WebRootPath, "uploads/coffeeroast");
    Directory.CreateDirectory(folder); 

    var path = Path.Combine(folder, fileName);
    using var stream = new FileStream(path, FileMode.Create);
    await dto.ImageFile.CopyToAsync(stream);

    dto.ImagePath = "/uploads/coffeeroast/" + fileName;

    await _coffeeRoastServices.AddCoffeeRoastAsync(dto);
    return RedirectToAction("CoffeeRoasts", new { productId = dto.ProductId });
}

[HttpGet]
public async Task<IActionResult> UpdateCoffeeRoast(int id)
{
    if (!IsAdmin()) return RedirectToAction("Login", "Admin");

    var dto = await _coffeeRoastServices.GetCoffeeRoastByIdAsync(id);
    if (dto == null) return NotFound();

    ViewBag.ProductId = dto.ProductId; 

    return View(dto);
}
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> UpdateCoffeeRoast(CoffeeRoastDto dto)
{
    if (!IsAdmin()) return RedirectToAction("Login", "Admin");
    
    ModelState.Remove("ImageFile");
    ModelState.Remove("ImagePath");

    if (!ModelState.IsValid)
    {
        ViewBag.ProductId = dto.ProductId;
        return View(dto);
    }
    
    if (dto.ImageFile != null && dto.ImageFile.Length > 0)
    {
        var fileName = Guid.NewGuid() + Path.GetExtension(dto.ImageFile.FileName);
        var path = Path.Combine(_env.WebRootPath, "uploads/coffeeroast", fileName);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        using var stream = new FileStream(path, FileMode.Create);
        await dto.ImageFile.CopyToAsync(stream);
        dto.ImagePath = "/uploads/coffeeroast/" + fileName;
    }


    await _coffeeRoastServices.UpdateCoffeeRoastAsync(dto);
    return RedirectToAction("CoffeeRoasts", new { productId = dto.ProductId });
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> DeleteCoffeeRoast(int id, int productId)
{
    if (!IsAdmin()) return RedirectToAction("Login", "Admin");

    await _coffeeRoastServices.DeleteCoffeeRoastAsync(new CoffeeRoastDto { Id = id });

    return RedirectToAction("CoffeeRoasts", new { productId });
}


}