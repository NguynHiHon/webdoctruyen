using Group4_ReadingComicWeb.Models;
using Group4_ReadingComicWeb.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Group4_ReadingComicWeb.Services.Implementations
{
    public class AdminComicService : IAdminComicService
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public AdminComicService(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IEnumerable<Comic>> GetAllComicsAsync()
        {
            return await _context.Comics
                .Include(c => c.Author)
                .Include(c => c.ComicTags).ThenInclude(ct => ct.Tag)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
        }

        public async Task<Comic?> GetComicByIdAsync(int id)
        {
            return await _context.Comics
                .Include(c => c.Author)
                .Include(c => c.Chapters)
                .Include(c => c.ComicTags).ThenInclude(ct => ct.Tag)
                .FirstOrDefaultAsync(m => m.ComicId == id);
        }

        public async Task<bool> CreateComicAsync(Comic comic, List<int> selectedTagIds, IFormFile? imageFile)
        {
            if (imageFile != null)
                comic.CoverImage = await SaveImage(imageFile);

            _context.Add(comic);
            await _context.SaveChangesAsync();

            if (selectedTagIds?.Any() == true)
            {
                var tags = selectedTagIds.Select(tagId => new ComicTag { ComicId = comic.ComicId, TagId = tagId });
                _context.ComicTags.AddRange(tags);
                await _context.SaveChangesAsync();
            }
            return true;
        }

        public async Task<bool> UpdateComicAsync(Comic comic, List<int> selectedTagIds, IFormFile? imageFile)
        {
            var existing = await _context.Comics.Include(c => c.ComicTags).FirstOrDefaultAsync(x => x.ComicId == comic.ComicId);
            if (existing == null) return false;

            existing.Title = comic.Title;
            existing.Description = comic.Description;
            existing.AuthorId = comic.AuthorId;
            existing.Status = comic.Status;

            if (imageFile != null)
                existing.CoverImage = await SaveImage(imageFile);

            // Cập nhật Tags
            _context.ComicTags.RemoveRange(existing.ComicTags);
            if (selectedTagIds != null)
            {
                foreach (var tagId in selectedTagIds)
                    _context.ComicTags.Add(new ComicTag { ComicId = comic.ComicId, TagId = tagId });
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteComicAsync(int id)
        {
            var comic = await _context.Comics.FindAsync(id);
            if (comic == null) return false;

            _context.Comics.Remove(comic);
            return await _context.SaveChangesAsync() > 0;
        }

        private async Task<string> SaveImage(IFormFile file)
        {
            string uploadsFolder = Path.Combine(_env.WebRootPath, "uploads/covers");
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

            string fileName = Guid.NewGuid().ToString() + "_" + file.FileName;
            string filePath = Path.Combine(uploadsFolder, fileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }
            return "/uploads/covers/" + fileName;
        }

    }
}