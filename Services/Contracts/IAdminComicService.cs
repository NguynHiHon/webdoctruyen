using Group4_ReadingComicWeb.Models;

namespace Group4_ReadingComicWeb.Services.Contracts
{
    public interface IAdminComicService
    {
        Task<IEnumerable<Comic>> GetAllComicsAsync();
        Task<Comic?> GetComicByIdAsync(int id);
        Task<bool> CreateComicAsync(Comic comic, List<int> selectedTagIds, IFormFile? imageFile);
        Task<bool> UpdateComicAsync(Comic comic, List<int> selectedTagIds, IFormFile? imageFile);
        Task<bool> DeleteComicAsync(int id);
    }
}