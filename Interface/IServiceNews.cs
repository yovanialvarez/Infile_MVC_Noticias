using WebApplication1.Models;

namespace WebApplication1.Interface
{
    public interface IServiceNews
    {
        Task<NewsApiResponse> GetNewsAsync();
        Article? GetArticleById(int id);
        List<Article> GetRelatedArticles(string autor, int currentArticleId, int count = 3);
        bool IsCacheValid();
    }
}
