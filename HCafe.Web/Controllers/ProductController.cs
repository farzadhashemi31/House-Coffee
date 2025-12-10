using Hcafe.Service.Contraxts;
using Hcafe.Service.Dtos.ProductDtos;
using Microsoft.AspNetCore.Mvc;

namespace HCafe.Web.Controllers;

public class ProductController (IProductServices _productServices, ICategoryServices _categoryServices , IWebHostEnvironment _env) : Controller
{
    private bool IsAdmin() => HttpContext.Session.GetString("isAdmin") == "true";

    public async Task<IActionResult> Products()
    {
        if (!IsAdmin()) return RedirectToAction("Login" , "Admin");

        var products = await _productServices.GetAllProductsAsync();
        return View(products);
    }

    [HttpGet]
    public async Task<IActionResult> AddProduct()
    {
        if (!IsAdmin()) return RedirectToAction("Login" , "Admin");

        ViewBag.Categories = await _categoryServices.GetAllCategoryNamesAsync();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> AddProduct(AddProductDto dto)
    {
        if (!IsAdmin()) return RedirectToAction("Login" , "Admin");

        if (dto.ImageFile == null || dto.ImageFile.Length == 0)
        {
            ModelState.AddModelError("ImageFile", "لطفاً یک عکس انتخاب کنید.");
            ViewBag.Categories = await _categoryServices.GetAllCategoryNamesAsync();
            return View(dto);
        }

        var fileName = Guid.NewGuid() + Path.GetExtension(dto.ImageFile.FileName);
        var path = Path.Combine(_env.WebRootPath, "uploads/productimg", fileName);

        using var stream = new FileStream(path, FileMode.Create);
        await dto.ImageFile.CopyToAsync(stream);

        dto.ImagePath = "/uploads/productimg/" + fileName;

        await _productServices.AddProductAsync(dto);
        return RedirectToAction("Products");
    }

    [HttpGet]
    public async Task<IActionResult> UpdateProduct(int id)
    {
        if (!IsAdmin()) return RedirectToAction("Login" , "Admin");

        var product = await _productServices.GetProductByIdAsync(id);
        if (product == null) return NotFound();

        var dto = new UpdateProductDto
        {
            Id = product.Id,
            PersianName = product.PersianName,
            EnglishName = product.EnglishName,
            Price = product.Price,
            ImagePath = product.ImagePath,
            OldImagePath = product.ImagePath,
            CategoryId = product.CategoryId
        };

        ViewBag.Categories = await _categoryServices.GetAllCategoryNamesAsync();
        return View( "UpdateProduct",dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateProduct(UpdateProductDto dto)
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Admin");

        dto.ImagePath = dto.OldImagePath; 

        if (dto.ImageFile != null && dto.ImageFile.Length > 0)
        {
            if (!string.IsNullOrEmpty(dto.OldImagePath) && 
                dto.OldImagePath != "/images/no-image.jpg" &&
                System.IO.File.Exists(Path.Combine(_env.WebRootPath, dto.OldImagePath.TrimStart('/'))))
            {
                System.IO.File.Delete(Path.Combine(_env.WebRootPath, dto.OldImagePath.TrimStart('/')));
            }

            var fileName = Guid.NewGuid() + Path.GetExtension(dto.ImageFile.FileName);
            var path = Path.Combine(_env.WebRootPath, "uploads/productimg", fileName);

            using var stream = new FileStream(path, FileMode.Create);
            await dto.ImageFile.CopyToAsync(stream);

            dto.ImagePath = "/uploads/productimg/" + fileName; 
        }
   
        ModelState.Remove("ImageFile");
        ModelState.Remove("ImagePath");

        if (!ModelState.IsValid)
        {
            ViewBag.Categories = await _categoryServices.GetAllCategoryNamesAsync();
            return View(dto);
        }

        await _productServices.UpdateProductAsync(dto);
        return RedirectToAction("Products");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        if (!IsAdmin()) return RedirectToAction("Login" , "Admin");

        await _productServices.DeleteProductAsync(id);
        return RedirectToAction("Products");
    }
    
}