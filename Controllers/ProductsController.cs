using Microsoft.AspNetCore.Hosting; 
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StokEnvanter.Starter.Data;
using StokEnvanter.Starter.Models;
using Microsoft.AspNetCore.Authorization;


namespace StokEnvanter.Starter.Controllers
{


    [Authorize]//bu controller yalnızca yetkili kullanıcılar tarafından erişilebilir
    public class ProductsController : Controller//bu controller yalnızca yetkili kullanıcılar tarafından erişilebilir
    {
            private readonly InventoryDbContext _context;//veritabanı context'i
        private readonly IWebHostEnvironment _environment;

        public ProductsController(InventoryDbContext context,IWebHostEnvironment environment)//veritabanı context'i
        {
                _context = context;//veritabanı context'i
            _environment = environment;
        }

        public async Task<IActionResult> Index(string arama, int? kategoriId)
        {
            var products = _context.Products
                .Include(p => p.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(arama))
            {
                products = products.Where(p =>
                    p.Name.Contains(arama) ||
                    p.Code.Contains(arama));
            }

            if (kategoriId.HasValue)
            {
                products = products.Where(p => p.CategoryId == kategoriId.Value);
            }

            ViewBag.Categories = await _context.Categories.ToListAsync();//
            ViewBag.SelectedCategory = kategoriId;

            var sonuc = await products
                .OrderBy(p => p.Name)
                .ToListAsync();//ürünleri listeleme

            return View(sonuc);
        }
        public async Task<IActionResult> Details(int id)
        {
            var product = await _context.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);//ürün bulunamazsa NotFound döndürülür
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
        public async Task<IActionResult>LowStock() //stok miktarı 5'ten az olan ürünleri listeleme
        {
            var products = await _context.Products.Include(p => p.Category).Where(p => p.StockQuantity < 5).OrderBy(p => p.StockQuantity).ToListAsync();
                return View(products);//stok miktarı 5'ten az olan ürünleri listeleme
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStock(int id, int miktar)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound();

            if (product.StockQuantity + miktar < 0)
            {
                TempData["mesaj"] = "Stok miktarı negatif olamaz.";
                return RedirectToAction(nameof(Index));
            }

            product.StockQuantity += miktar;

            if (miktar != 0)
            {
                var movement = new StockMovement
                {
                    ProductId = id,
                    QuantityChange = miktar,
                    MovementDate = DateTime.Now
                };

                _context.StockMovements.Add(movement);
            }

            await _context.SaveChangesAsync();

            TempData["mesaj"] = "Stok miktarı güncellendi.";
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await _context.Categories.ToListAsync();//kategoriler listesi
            return View();//kategoriler listesi
        }
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _context.Products.FindAsync(id);//kategori bulunamazsa NotFound döndürülür
            if (product == null)
            {
                return NotFound();
            }
            ViewBag.categories = await _context.Categories.ToListAsync();//kategoriler listesi
            return View(product);//kategoriler listesi
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product, IFormFile? imageFile)
        {
            if (id != product.Id)
            {
                return NotFound();
            }

            var existingProduct = await _context.Products.FindAsync(id);

            if (existingProduct == null)
            {
                return NotFound();
            }

            // Yeni fotoğraf seçildiyse kontrol et
            if (imageFile != null && imageFile.Length > 0)
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError("ImagePath", "Sadece JPG, JPEG, PNG ve WEBP fotoğrafları yükleyebilirsiniz.");
                }

                if (imageFile.Length > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError("ImagePath", "Fotoğraf boyutu en fazla 5 MB olabilir.");
                }
            }

            if (ModelState.IsValid)
            {
                existingProduct.Code = product.Code;
                existingProduct.Name = product.Name;
                existingProduct.Description = product.Description;
                existingProduct.Price = product.Price;
                existingProduct.StockQuantity = product.StockQuantity;
                existingProduct.CategoryId = product.CategoryId;

                // Yeni fotoğraf seçilmişse kaydet
                if (imageFile != null && imageFile.Length > 0)
                {
                    var webRootPath = _environment.WebRootPath
                        ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

                    var uploadsFolder = Path.Combine(webRootPath, "uploads", "products");

                    Directory.CreateDirectory(uploadsFolder);

                    var fileName = Guid.NewGuid().ToString("N")
                        + Path.GetExtension(imageFile.FileName).ToLowerInvariant();

                    var filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }

                    existingProduct.ImagePath = "/uploads/products/" + fileName;
                }

                await _context.SaveChangesAsync();

                TempData["Mesaj"] = "Ürün başarıyla güncellendi!";

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = await _context.Categories.ToListAsync();

            return View(product);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product, IFormFile? imageFile)
        {
            // Fotoğraf kontrolü
            if (imageFile != null && imageFile.Length > 0)
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError("ImagePath", "Sadece JPG, JPEG, PNG ve WEBP fotoğrafları yükleyebilirsiniz.");
                }

                if (imageFile.Length > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError("ImagePath", "Fotoğraf boyutu en fazla 5 MB olabilir.");
                }
            }

            if (ModelState.IsValid)
            {
                string? savedImageFullPath = null;

                try
                {
                    // Fotoğraf varsa kaydet
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        var webRootPath = _environment.WebRootPath
                            ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

                        var uploadsFolder = Path.Combine(webRootPath, "uploads", "products");

                        Directory.CreateDirectory(uploadsFolder);

                        var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
                        var fileName = Guid.NewGuid().ToString("N") + extension;

                        savedImageFullPath = Path.Combine(uploadsFolder, fileName);

                        using var stream = new FileStream(savedImageFullPath, FileMode.Create);
                        await imageFile.CopyToAsync(stream);

                        product.ImagePath = "/uploads/products/" + fileName;
                    }

                    _context.Products.Add(product);
                    await _context.SaveChangesAsync();

                    TempData["Mesaj"] = "Ürün başarıyla kaydedildi!";

                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex) when (
                    ex.InnerException?.Message.Contains(
                        "UNIQUE constraint failed",
                        StringComparison.OrdinalIgnoreCase) == true)
                {
                    _context.Entry(product).State = EntityState.Detached;

                    if (savedImageFullPath != null && System.IO.File.Exists(savedImageFullPath))
                    {
                        System.IO.File.Delete(savedImageFullPath);
                    }

                    ModelState.AddModelError(
                        nameof(product.Code),
                        "Bu ürün kodu zaten kullanılıyor!");
                }
            }

            ViewBag.Categories = await _context.Categories.ToListAsync();

            return View(product);
        }

    }
    
}
