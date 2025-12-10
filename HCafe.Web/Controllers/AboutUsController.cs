using Hcafe.Service.Contraxts;
using Hcafe.Service.Dtos.AboutUsDto;
using Microsoft.AspNetCore.Mvc;

namespace HCafe.Web.Controllers;

[Route("[controller]/[action]")]
public class AboutUsController ( IAboutUsServices _aboutUsServices ,  IWebHostEnvironment _env) : Controller
{
    private bool IsAdmin() => HttpContext.Session.GetString("isAdmin") == "true";
 

public async Task<IActionResult> AboutUsList()
{
    if (!IsAdmin()) return RedirectToAction("Login" , "Admin");

    var data = await _aboutUsServices.GetAllAboutUsAsync();
    return View(data);
}

[HttpGet]
public IActionResult AddAboutUs()
{
    if (!IsAdmin()) return RedirectToAction("Login" , "Admin");

    return View(new AboutUsDto());
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> AddAboutUs(AboutUsDto dto)
{
    if (!IsAdmin()) return RedirectToAction("Login", "Admin");

 
    ModelState.Remove("ImagePath");

    if (!ModelState.IsValid)
        return View(dto);


    if (dto.ImageFile == null || dto.ImageFile.Length == 0)
    {
        ModelState.AddModelError("ImageFile", "لطفاً یک عکس انتخاب کنید.");
        return View(dto);
    }

    try
    {

        var uploadFolder = Path.Combine(_env.WebRootPath, "uploads", "aboutus");
        Directory.CreateDirectory(uploadFolder);


        var fileName = Guid.NewGuid().ToString("N") + Path.GetExtension(dto.ImageFile.FileName);
        var fullPath = Path.Combine(uploadFolder, fileName);

        using (var stream = new FileStream(fullPath, FileMode.Create))
        {
            await dto.ImageFile.CopyToAsync(stream);
        }


        dto.ImagePath = "/uploads/aboutus/" + fileName;
    }
    catch (Exception ex)
    {

        ModelState.AddModelError("", "خطا در آپلود فایل: " + ex.Message);
        return View(dto);
    }


    await _aboutUsServices.AddAboutUsAsync(dto);

    return RedirectToAction("AboutUsList");
}
[HttpPost]
public async Task<IActionResult> DeleteAboutUs(int id )
{
    if (!IsAdmin()) 
        return RedirectToAction("Login", "Admin");

    await _aboutUsServices.DeleteAboutUsAsync(id);

    return RedirectToAction("AboutUsList");
}


}