using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Store.Data;
using Store.Models;

namespace Store.Controllers;

[Authorize]
public class CartController : Controller
{
    private readonly ApplicationDbContext _db;
    public CartController(ApplicationDbContext db) { _db = db; }

    [HttpGet("/cart")]
    public async Task<IActionResult> Index()
    {
        var username = User.Identity!.Name!;
        var items = await _db.CartItems.Include(c => c.Product)
            .Where(c => c.Username == username)
            .ToListAsync();

        ViewBag.Total = items.Sum(i => i.Product!.Price * i.Quantity);
        return View(items);
    }

    [HttpPost("/cart/add/{productId:int}")]
    public async Task<IActionResult> Add(int productId)
    {
        var username = User.Identity!.Name!;
        var product = await _db.Products.FindAsync(productId);
        if (product == null) return NotFound();

        var item = await _db.CartItems.FirstOrDefaultAsync(c => c.Username == username && c.ProductId == productId);

        if (item == null)
        {
            item = new CartItem { Username = username, ProductId = productId, Quantity = 1 };
            _db.CartItems.Add(item);
        }
        else
        {
            item.Quantity++;
        }

        await _db.SaveChangesAsync();
        TempData["Success"] = "Product added to cart.";
        return RedirectToAction("Index", "Products");
    }

    [HttpPost("/cart/delete/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var username = User.Identity!.Name!;
        var item = await _db.CartItems.FirstOrDefaultAsync(c => c.Id == id && c.Username == username);
        if (item != null)
        {
            _db.CartItems.Remove(item);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Item removed from cart.";
        }
        return RedirectToAction("Index");
    }

}
