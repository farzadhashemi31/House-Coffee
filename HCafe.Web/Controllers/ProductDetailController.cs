using Hcafe.Service.Contraxts;
using Hcafe.Service.Dtos.ProductDetailDtos;
using Microsoft.AspNetCore.Mvc;

namespace HCafe.Web.Controllers;

public class ProductDetailController : Controller
{
    private readonly IProductDetailService _productDetailService;
    private readonly IWebHostEnvironment _env;
    private bool IsAdmin() => HttpContext.Session.GetString("isAdmin") == "true";

    public ProductDetailController(IProductDetailService productDetailService, IWebHostEnvironment env)
    {
        _productDetailService = productDetailService;
        _env = env;
    }

    [HttpGet]
    public async Task<IActionResult> ProductDetails(int productId)
    {
        if (productId <= 0)
            return BadRequest("شناسه محصول نامعتبر است");

        var productDetails = await _productDetailService.GetAllProductDetailsInProductAsync(productId);
        ViewBag.ProductId = productId;
        return View(productDetails);
    }
    
    [HttpGet]
    public IActionResult AddProductDetail(int productId)
    {
        if (productId <= 0)
            return BadRequest("ProductId الزامی است");

        var dto = new ProductDetailDto
        {
            ProductId = productId
        };

        return View(dto);
    }

    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddProductDetail(ProductDetailDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            ModelState.AddModelError("Name", "نام زیرمحصول الزامی است");

        if (dto.Price <= 0)
            ModelState.AddModelError("Price", "قیمت باید بیشتر از صفر باشد");

        if (!ModelState.IsValid)
            return View(dto);

        if (dto.ImageFile != null && dto.ImageFile.Length > 0)
        {
            var uploadPath = Path.Combine(_env.WebRootPath, "uploads/productDetails");
            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            var fileName = Guid.NewGuid() + Path.GetExtension(dto.ImageFile.FileName);
            var filePath = Path.Combine(uploadPath, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await dto.ImageFile.CopyToAsync(stream);

            dto.ImagePath = "/uploads/productDetails/" + fileName;
        }
        else
        {
            dto.ImagePath = "/images/no-image.jpg"; 
        }

        try
        {
            await _productDetailService.AddProductDetail(dto);
            return RedirectToAction(nameof(ProductDetails), new { productId = dto.ProductId });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "خطا در ذخیره: " + ex.Message);
            if (ex.InnerException != null)
                ModelState.AddModelError("", "جزئیات: " + ex.InnerException.Message);

            return View(dto);
        }
    }
    
    [HttpGet]
    public async Task<IActionResult> UpdateProductDetail(int id)
    {
        if (id <= 0)
            return BadRequest("شناسه نامعتبر است");

        var detail = await _productDetailService.GetProductDetailByIdAsync(id);
    
        if (detail == null)
            return NotFound("زیرمحصول یافت نشد");

        // این خط رو حتماً داشته باش
        detail.OldImagePath = detail.ImagePath;

        return View(detail);
    }

   
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateProductDetail(ProductDetailDto dto)
    {
       
        if (dto.Id <= 0)
            return BadRequest("شناسه زیرمحصول الزامی است");

       
        if (!ModelState.IsValid)
            return View(dto);

        try
        {
           
            if (dto.ImageFile != null && dto.ImageFile.Length > 0)
            {
              
                if (!string.IsNullOrEmpty(dto.OldImagePath) && 
                    dto.OldImagePath != "/images/no-image.jpg" &&
                    System.IO.File.Exists(Path.Combine(_env.WebRootPath, dto.OldImagePath.TrimStart('/'))))
                {
                    System.IO.File.Delete(Path.Combine(_env.WebRootPath, dto.OldImagePath.TrimStart('/')));
                }

                // آپلود عکس جدید
                if (dto.ImageFile == null || dto.ImageFile.Length == 0)
                    throw new Exception("فایل ارسال نشده");

                var uploadFolder = Path.Combine(_env.WebRootPath, "uploads", "productDetails");
                Directory.CreateDirectory(uploadFolder);

                var extension = Path.GetExtension(dto.ImageFile.FileName);
                var fileName = $"{Guid.NewGuid()}{extension}";
                var filePath = Path.Combine(uploadFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await dto.ImageFile.CopyToAsync(stream);
                }

                dto.ImagePath = "/uploads/productDetails/" + fileName;
            }
            else
            {
                dto.ImagePath = dto.OldImagePath;
            }
            
            await _productDetailService.UpdateProductDetail(dto);
            
            return RedirectToAction("ProductDetails", new { productId = dto.ProductId });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "خطا در ویرایش: " + ex.Message);
            if (ex.InnerException != null)
                ModelState.AddModelError("", "جزئیات: " + ex.InnerException.Message);

            return View(dto);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteProductDetail(int id, int productId = 0)
    {
        if (!IsAdmin()) 
            return RedirectToAction("Login", "Admin");

        await _productDetailService.DeleteProductDetail(id);

        // اگه productId صفر بود، یه راه پیش‌فرض بده
        return RedirectToAction("ProductDetails", new { productId = productId > 0 ? productId : 1 });
    }
    
    [HttpGet]
    public async Task<IActionResult> AddSale([FromQuery] int productId)
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Admin");

        if (productId <= 0)
        {
            TempData["Error"] = "شناسه محصول نامعتبر است.";
            return RedirectToAction("ProductDetails");
        }

        var product = await _productDetailService.GetProductDetailByIdAsync(productId);

        if (product == null)
        {
            TempData["Error"] = "محصول یافت نشد!";
            return RedirectToAction("ProductDetails");
        }

        var dto = new ProductDetailSaleDto
        {
            ProductId = product.Id,
            Price = product.Price
        };

        return View(dto);
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddSale(ProductDetailSaleDto dto)
    {
        System.Diagnostics.Debug.WriteLine($"POST دریافت شد → ProductId={dto.ProductId}, Price={dto.Price}, درصد={dto.PercentageSale}");

        if (!IsAdmin()) return RedirectToAction("Login", "Admin");

        if (dto.ProductId <= 0)
        {
            ModelState.AddModelError("", "شناسه محصول نامعتبر است.");
            return View(dto);
        }

        try
        {
            await _productDetailService.AddSale(dto);
            TempData["Success"] = "تخفیف با موفقیت اعمال شد!";
            return RedirectToAction("ProductDetails", new { productId = dto.ProductId });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "خطا: " + ex.Message);
            return View(dto);
        }
    }

    public async Task<IActionResult> DeleteSale(int id, int productId = 0)
    {
        if (!IsAdmin()) 
            return RedirectToAction("Login", "Admin");
        
        await _productDetailService.DeleteProductDetailSale(id);

    
        return RedirectToAction("ProductDetails", new { productId = productId > 0 ? productId : 1 });
    }
    
    
    
    
}