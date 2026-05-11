using AdminPanelApp.DAL;
using AdminPanelApp.Models;
using Microsoft.AspNetCore.Mvc;
namespace AdminPanelApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        private readonly IWebHostEnvironment _env;
        private readonly AppDbContext _context;
        public CategoryController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public IActionResult Index()
        {
            List<Category> category = _context.Categories.ToList();
            return View(category);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Category category)
        {
            if (category.ImageFile == null)
            {
                ModelState.AddModelError("ImageFile", "Zəhmət olmasa şəkil seçin.");
                return View(category);
            }
            if (!category.ImageFile.ContentType.Contains("image/"))
            {
                ModelState.AddModelError("ImageFile", "Fayl formatı yalnız şəkil (jpg, png və s.) olmalıdır.");
                return View(category);
            }
            if (category.ImageFile.Length > 2 * 1024 * 1024)
            {
                ModelState.AddModelError("ImageFile", "Şəkil ölçüsü maksimum 2MB ola bilər.");
                return View(category);
            }
            if (ModelState.IsValid)
            {
                string path = Path.Combine(_env.WebRootPath, "uploads", category.ImageUrl);
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    category.ImageFile.CopyTo(stream);
                }
                category.ImageUrl = category.ImageFile.FileName;
                _context.Categories.Add(category);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }
        [HttpPost]
        public IActionResult SoftDelete(int id)
        {
            var slider = _context.Categories.Find(id);
            if (slider == null) return NotFound();
            slider.IsDeleted = true;
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public IActionResult Update(int id)
        {
            var category = _context.Categories.Find(id);

            if (category == null)
                return NotFound();

            return View(category);
        }
        [HttpPost]
        public IActionResult Restore(int id)
        {
            var category = _context.Categories.Find(id);

            if (category == null)
                return NotFound();

            category.IsDeleted = false;

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
    }



