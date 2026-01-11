using CompanyNewsPortal.Models;

namespace CompanyNewsPortal.Services
{
    public interface INewsService
    {
        // Sesuai perintah: Fungsi minimal GetAllNews
        IEnumerable<NewsItemDto> GetAllNews();

        // Sesuai perintah: Fungsi minimal GetNewsById
        NewsItemDto? GetNewsById(int id);
    }
}