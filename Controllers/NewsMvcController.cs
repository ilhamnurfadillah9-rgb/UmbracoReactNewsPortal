using Microsoft.AspNetCore.Mvc;
using CompanyNewsPortal.Services;

namespace CompanyNewsPortal.Controllers
{
    public class NewsMvcController : Controller
    {
        private readonly INewsService _newsService;

        public NewsMvcController(INewsService newsService)
        {
            _newsService = newsService;
        }

        [Route("newsmvc")]
        public IActionResult Index()
        {
            var newsList = _newsService.GetAllNews();
            return View(newsList);
        }

        [Route("newsmvc/detail/{id}")]
        public IActionResult Detail(int id)
        {
            var newsItem = _newsService.GetNewsById(id);
            if (newsItem == null) return NotFound();
            return View(newsItem);
        }
    }
}