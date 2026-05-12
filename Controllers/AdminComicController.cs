using Group4_ReadingComicWeb.Models;
using Group4_ReadingComicWeb.Services.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Group4_ReadingComicWeb.Controllers
{
    [Authorize(Roles = "Admin")] // Đảm bảo chỉ Admin mới vào được
    public class AdminComicController : Controller
    {
        private readonly IAdminComicService _comicService;
        private readonly AppDbContext _context; // Dùng để load nhanh SelectList Tags/Authors

        public AdminComicController(IAdminComicService comicService, AppDbContext context)
        {
            _comicService = comicService;
            _context = context;
        }

        // GET: AdminComic
        public async Task<IActionResult> Index()
        {
            ViewData["Breadcrumb"] = "Comics Management";
            var comics = await _comicService.GetAllComicsAsync();
            return View(comics);
        }

        // GET: AdminComic/Create
        public IActionResult Create()
        {
            ViewBag.Authors = new SelectList(_context.Users, "UserId", "Username");
            ViewBag.Tags = _context.Tags.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Comic comic, List<int> selectedTagIds, IFormFile? imageFile)
        {
            if (ModelState.IsValid)
            {
                await _comicService.CreateComicAsync(comic, selectedTagIds, imageFile);
                TempData["Success"] = "Created comic successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(comic);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _comicService.DeleteComicAsync(id);
            if (result) TempData["Success"] = "Comic deleted!";
            else TempData["Error"] = "Delete failed!";
            return RedirectToAction(nameof(Index));
        }
        // GET: AdminComic/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var comic = await _comicService.GetComicByIdAsync(id);
            if (comic == null)
            {
                TempData["Error"] = "Comic not found!";
                return RedirectToAction(nameof(Index));
            }

            ViewData["Breadcrumb"] = "Comic Details";
            return View(comic);
        }
    }
}