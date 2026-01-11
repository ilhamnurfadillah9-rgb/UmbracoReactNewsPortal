using Microsoft.AspNetCore.Mvc;
using CompanyNewsPortal.Services;
using System.Linq;

namespace CompanyNewsPortal.Controllers
{
    [Route("api/news")]
    [ApiController]
    public class NewsController : ControllerBase
    {
        private readonly INewsService _newsService;

        public NewsController(INewsService newsService)
        {
            _newsService = newsService;
        }

        [HttpGet]
        public IActionResult GetAllNews()
        {
            var newsList = _newsService.GetAllNews();

            // Menggunakan .Select untuk membungkus data dengan 'url'
            var response = newsList.Select(n => new {
                id = n.Id,
                title = n.Title, // Pastikan di NewsItemDto namanya 'Title'
                publishDate = n.PublishDate, // Pastikan di NewsItemDto namanya 'PublishDate'
                url = $"/newsmvc/detail/{n.Id}"
            });

            return Ok(response);
        }

        [HttpGet("{id}")]
        public IActionResult GetNewsById(int id)
        {
            var newsItem = _newsService.GetNewsById(id);
            if (newsItem == null) return NotFound(new { message = "Berita tidak ditemukan" });

            return Ok(newsItem);
        }
    }
}