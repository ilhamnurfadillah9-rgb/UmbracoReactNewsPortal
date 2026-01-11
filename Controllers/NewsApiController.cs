using Microsoft.AspNetCore.Mvc;
using CompanyNewsPortal.Services; // Namespace disesuaikan dengan Solution Explorer Anda
using System.Linq;

namespace CompanyNewsPortal.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NewsApiController : ControllerBase
    {
        private readonly INewsService _newsService;

        public NewsApiController(INewsService newsService)
        {
            _newsService = newsService;
        }

        [HttpGet]
        public IActionResult GetNews()
        {
            // GetAllNews() Anda sudah mengembalikan daftar NewsItemDto
            var allNews = _newsService.GetAllNews();

            if (allNews == null) return NotFound();

            // Karena sudah jadi DTO, panggil propertinya langsung (Title, PublishDate)
            var result = allNews.Select(x => new {
                id = x.Id,
                title = x.Title,          // Langsung panggil Title (bukan .Value)
                publishDate = x.PublishDate // Langsung panggil PublishDate
            });

            return Ok(result);
        }
    }
}