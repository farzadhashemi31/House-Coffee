using Hcafe.Service.Contraxts;
using Hcafe.Service.Dtos.CategoryDtos;
using Microsoft.AspNetCore.Mvc;

namespace HCafe.Web.Controllers;

public class CategoryController (ICategoryServices _categoryServices , IMenuServices _menuServices , IWebHostEnvironment _env) : Controller
{
    
    private bool IsAdmin() => HttpContext.Session.GetString("isAdmin") == "true";
    public async Task<IActionResult> Categories()
    {
        if (!IsAdmin()) return RedirectToAction("Login" , "Admin");

        var categories = await _categoryServices.GetAllCategoriesAsync();
        return View(categories);
    }

    [HttpGet]
    public async Task<IActionResult> AddCategory()
    {
        if (!IsAdmin()) return RedirectToAction("Login" , "Admin");

        ViewBag.Menus = await _menuServices.GetAllMenusNamesAsync();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> AddCategory(CategoryDto dto)
    {
        if (!IsAdmin()) return RedirectToAction("Login" , "Admin");

        if (!ModelState.IsValid)
        {
            ViewBag.Menus = await _menuServices.GetAllMenusNamesAsync();
            return View(dto);
        }

        await _categoryServices.AddCategoryAsync(dto);
        return RedirectToAction("Categories");
    }

    [HttpGet]
    public async Task<IActionResult> UpdateCategory(int id)
    {
        if (!IsAdmin()) return RedirectToAction("Login" , "Admin");

        var category = await _categoryServices.GetCategoryByIdAsync(id);
        if (category == null) return NotFound();

        ViewBag.Menus = await _menuServices.GetAllMenusNamesAsync();
        return View(category);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateCategory(CategoryDto dto)
    {
        if (!IsAdmin()) return RedirectToAction("Login" , "Admin");

        if (!ModelState.IsValid)
        {
            ViewBag.Menus = await _menuServices.GetAllMenusNamesAsync();
            return View(dto);
        }

        await _categoryServices.UpdateCategoryAsync(dto);
        return RedirectToAction("Categories");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        if (!IsAdmin()) return RedirectToAction("Login" , "Admin");

        await _categoryServices.DeleteCategoryAsync(id);
        return RedirectToAction("Categories");
    }

   
}