using KafeProject.Models.Categories;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using static KafeProject.Models.Categories.ResultCategories;

namespace KafeProject.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly HttpClient _httpClient;

        public CategoriesController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public CategoriesController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7177/api/"); // senin API adresin
        }

        public async Task<IActionResult> GetAllCategories()
        {
            var categories = await _httpClient.GetFromJsonAsync<ApiResponse<List<ResultCategories>>>("categories");
            return Ok(categories);
        }
    }
}
