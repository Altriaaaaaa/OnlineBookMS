using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OnlineBookMS.Data;
using OnlineBookMS.Models;
using OnlineBookMS.ViewModels;

namespace OnlineBookMS.Controllers
{
    public class BookController : Controller
    {
        private readonly AppDbContext _db;

        public BookController(AppDbContext db)
        {
            _db = db;
        }

        // ===== 权限检查工具 =====
        private bool IsAdmin() => HttpContext.Session.GetString("Role") == "Admin";
        private bool IsLoggedIn() => HttpContext.Session.GetString("UserName") != null;

        // ===== 图书列表（支持搜索+分类筛选+分页）=====
        public async Task<IActionResult> Index(string? keyword, int? categoryId, int page = 1)
        {
            int pageSize = 9;

            var query = _db.Books
                .Where(b => !b.IsDeleted)
                .Include(b => b.Category)
                .AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
                query = query.Where(b =>
                    b.Title.Contains(keyword) || b.Author.Contains(keyword));

            if (categoryId.HasValue)
                query = query.Where(b => b.CategoryId == categoryId);

            int total = await query.CountAsync();

            var books = await query
                .OrderByDescending(b => b.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.Keyword = keyword;
            ViewBag.CategoryId = categoryId;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(total / (double)pageSize);
            ViewBag.Categories = await _db.Categories.ToListAsync();

            return View(books);
        }

        // ===== 图书详情 =====
        public async Task<IActionResult> Detail(int id)
        {
            var book = await _db.Books
                .Include(b => b.Category)
                .FirstOrDefaultAsync(b => b.Id == id && !b.IsDeleted);

            if (book == null) return NotFound();
            return View(book);
        }

        // ===== 添加图书（仅管理员）=====
        [HttpGet]
        public IActionResult Create()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            ViewBag.Categories = new SelectList(_db.Categories, "Id", "Name");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Book book)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(_db.Categories, "Id", "Name");
                return View(book);
            }

            book.CreatedAt = DateTime.Now;
            _db.Books.Add(book);
            await _db.SaveChangesAsync();

            TempData["Success"] = "图书添加成功！";
            return RedirectToAction("Index");
        }

        // ===== 获取单本图书 JSON（AJAX 用）=====
        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
            var book = await _db.Books.FindAsync(id);
            if (book == null) return NotFound();

            return Json(new
            {
                book.Id,
                book.Title,
                book.Author,
                book.ISBN,
                book.Price,
                book.Stock,
                book.CategoryId,
                book.Description
            });
        }

        // ===== 编辑图书（AJAX POST，仅管理员）=====
        [HttpPost]
        public async Task<IActionResult> Edit(Book book)
        {
            if (!IsAdmin())
                return Json(new { success = false, message = "无权限" });

            var existing = await _db.Books.FindAsync(book.Id);
            if (existing == null)
                return Json(new { success = false, message = "图书不存在" });

            existing.Title = book.Title;
            existing.Author = book.Author;
            existing.ISBN = book.ISBN;
            existing.Price = book.Price;
            existing.Stock = book.Stock;
            existing.CategoryId = book.CategoryId;
            existing.Description = book.Description;

            await _db.SaveChangesAsync();
            return Json(new { success = true });
        }

        // ===== 软删除（AJAX POST，仅管理员）=====
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAdmin())
                return Json(new { success = false, message = "无权限" });

            var book = await _db.Books.FindAsync(id);
            if (book == null)
                return Json(new { success = false, message = "图书不存在" });

            book.IsDeleted = true;
            await _db.SaveChangesAsync();

            return Json(new { success = true });
        }
    }
}