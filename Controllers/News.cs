using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Interface;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [Authorize]
    public class News : Controller
    {
        private readonly IServiceNews ServiceNews;

        public News(IServiceNews serviceNews, IConfiguration configuration)
        { 
            this.ServiceNews = serviceNews;
        }

        // GET: Noticias
        public async Task<ActionResult> Index()
        {
            NewsApiResponse newsApiResponse = await this.ServiceNews.GetNewsAsync();

            return View(newsApiResponse);
        }

        public async Task<IActionResult> Details(int id)
        {
            if (!this.ServiceNews.IsCacheValid())
            {
                await this.ServiceNews.GetNewsAsync();
            }

            Article? article = this.ServiceNews.GetArticleById(id);

            if (article == null)
            {
                TempData["Error"] = "No se encontró la noticia solicitada.";
                return RedirectToAction("Index");
            }

            // Obtener artículos relacionados
            ViewBag.RelatedArticles = this.ServiceNews.GetRelatedArticles(article.Author, id, 3);

            return View(article);
        }

        public IActionResult ReadOriginal(string url)
        {
            if (string.IsNullOrEmpty(url))
            {
                TempData["Error"] = "URL no válida.";
                return RedirectToAction("Index");
            }

            return Redirect(url);
        }

    }
}
