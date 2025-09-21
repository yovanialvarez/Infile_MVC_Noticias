using System.Text.Json;
using WebApplication1.Interface;
using WebApplication1.Models;

namespace WebApplication1.Implementacion
{
    public class ServiceNews : IServiceNews
    {
        private readonly HttpClient httpClient;
        private readonly IConfiguration Configuration;
        private readonly string ApiKey;
        private readonly string BaseUrl;
        private static List<Article> CachedArticles = new();

        public ServiceNews(HttpClient httpClient, IConfiguration configuration)
        {
            this.httpClient = httpClient;
            this.Configuration = configuration;
            this.ApiKey = this.Configuration["NewsAPI:ApiKey"];
            this.BaseUrl = this.Configuration["NewsAPI:BaseUrl"];
        }

        public async Task<NewsApiResponse> GetNewsAsync()
        {
            try
            {
                string url = $"{this.BaseUrl}/top-headlines?country=us&category=business&apiKey={this.ApiKey}";
                var response = await this.httpClient.GetAsync(url);

                // Validar la respuesta
                if (!response.IsSuccessStatusCode)
                {
                    return null;
                }

                // Leer el contenido JSON
                var jsonContent = await response.Content.ReadAsStringAsync();
                NewsApiResponse apiResponse = JsonSerializer.Deserialize<NewsApiResponse>(jsonContent);
                this.AssignIdsToArticles(apiResponse.Articles);

                CachedArticles = apiResponse.Articles;
                return apiResponse;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Excepción: {ex.Message}");
                return null;
            }
        }

        public Article? GetArticleById(int id)
        {
            return CachedArticles.FirstOrDefault(a => a.Id == id);
        }

        public List<Article> GetRelatedArticles(string autor, int currentArticleId, int count = 3)
        {
            return CachedArticles
                .Where(a => a.Id != currentArticleId && a.Author == autor)
                .Take(count)
                .ToList();
        }

        public bool IsCacheValid()
        {
            return CachedArticles.Any();
        }

        private void AssignIdsToArticles(List<Article> articles)
        {
            for (int i = 0; i < articles.Count; i++)
            {
                var article = articles[i];

                 article.Id = (i + 1);
            }
        }
    }
}
