using Microsoft.AspNetCore.Mvc;
using Store.Data;
using Store.Models;

namespace Store.Controllers;

public class AdminController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IWebHostEnvironment _env;

    public AdminController(ApplicationDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    [HttpGet("/admin-panel")]
    public IActionResult AdminPanel() => View(new Product());

    [HttpPost("/admin-panel")]
    public async Task<IActionResult> AdminPanel(Product model, IFormFile? imageFile)
    {
        if (!ModelState.IsValid) return View(model);

        if (imageFile != null && imageFile.Length > 0)
        {
            // مسیر پوشه wwwroot/images
            var uploadPath = Path.Combine(_env.WebRootPath, "images");
            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            var fileName = Path.GetFileName(imageFile.FileName);
            var filePath = Path.Combine(uploadPath, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await imageFile.CopyToAsync(stream);

            // مسیر برای نمایش در HTML
            model.ImagePath = "/images/" + fileName;
        }

        _db.Products.Add(model);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Product added successfully.";
        return RedirectToAction("AdminPanel");
    }
}
