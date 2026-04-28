using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineBookMS.Data;

namespace OnlineBookMS.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;

        public HomeController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            // 最新3本书用于轮播
            var newBooks = await _db.Books
                .Where(b => !b.IsDeleted)
                .Include(b => b.Category)
                .OrderByDescending(b => b.CreatedAt)
                .Take(3)
                .ToListAsync();

            // 所有分类
            var categories = await _db.Categories.ToListAsync();

            // 各分类书籍数量
            var categoryCounts = await _db.Books
                .Where(b => !b.IsDeleted)
                .GroupBy(b => b.CategoryId)
                .Select(g => new { CategoryId = g.Key, Count = g.Count() })
                .ToListAsync();

            ViewBag.NewBooks = newBooks;
            ViewBag.Categories = categories;
            ViewBag.CategoryCounts = categoryCounts
                .ToDictionary(x => x.CategoryId, x => x.Count);

            return View();
        }
    }
}