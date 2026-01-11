using CompanyNewsPortal.Models;
using Umbraco.Cms.Core.Web;
using Umbraco.Extensions;
using Umbraco.Cms.Core.Models.PublishedContent;

namespace CompanyNewsPortal.Services
{
    public class NewsService : INewsService
    {
        private readonly IUmbracoContextAccessor _umbracoContextAccessor;

        public NewsService(IUmbracoContextAccessor umbracoContextAccessor)
        {
            _umbracoContextAccessor = umbracoContextAccessor;
        }

        public IEnumerable<NewsItemDto> GetAllNews()
        {
            var contentQuery = _umbracoContextAccessor.GetRequiredUmbracoContext().Content;

            // MENGAMBIL SEMUA KONTEN YANG ADA DI LEVEL ATAS (ROOT)
            // Cara ini pasti mengambil semua item yang Anda buat di menu Content
            var nodes = contentQuery?.GetAtRoot() ?? Enumerable.Empty<IPublishedContent>();

            return nodes.Select(x => MapToDto(x));
        }

        public NewsItemDto? GetNewsById(int id)
        {
            var contentQuery = _umbracoContextAccessor.GetRequiredUmbracoContext().Content;
            var node = contentQuery?.GetById(id);
            if (node == null) return null;
            return MapToDto(node);
        }

        private NewsItemDto MapToDto(IPublishedContent x)
        {
            return new NewsItemDto
            {
                Id = x.Id,
                Title = x.Value<string>("title") ?? x.Name,
                Summary = x.Value<string>("summary") ?? string.Empty,
                Content = x.Value<string>("content") ?? string.Empty,
                PublishDate = x.Value<DateTime>("publishDate") != default
                              ? x.Value<DateTime>("publishDate")
                              : x.CreateDate,
                IsFeature = x.Value<bool>("isFeature")
            };
        }
    }
}