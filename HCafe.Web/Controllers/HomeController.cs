using System.Diagnostics;
using Hcafe.Service.Contraxts;
using Microsoft.AspNetCore.Mvc;


namespace HCafe.Web.Controllers;

public class HomeController (ICategoryServices _categoryServices , IAboutUsServices _aboutUsServices , IProductDetailService _productDetailService) : Controller
{
 

    public IActionResult Index()
    {
        return View();
    }

    public async Task<IActionResult> Cafe()
    {
        ViewBag.CategoryWithProduct = await _categoryServices.GetAllCategoriesWithProductAsync(1);
        ViewBag.Categories = await _categoryServices.GetAllCategoryWithMenuIdAsync(1);
        ViewBag.AboutUs = await _aboutUsServices.GetAllAboutUsAsync();
        return View();
    }

    public async Task<IActionResult> Snack()
    {
        ViewBag.CategoryWithProduct = await _categoryServices.GetAllCategoriesWithProductAsync(2);
        ViewBag.Categories = await _categoryServices.GetAllCategoryWithMenuIdAsync(2);
        ViewBag.AboutUs = await _aboutUsServices.GetAllAboutUsAsync();
        return View();
    }

    public async Task<IActionResult> Detail(int id)
    {
        var details = await _productDetailService.GetAllDetailsInProduct(id);
        
        return View(details);
    }

    public async Task<IActionResult> SnackDetail(int id)
    {
        var details = await _productDetailService.GetAllDetailsInProduct(id);
        return View(details);
    }
    
    public IActionResult TestSignalR()
    {
        return View();
    }
  
}