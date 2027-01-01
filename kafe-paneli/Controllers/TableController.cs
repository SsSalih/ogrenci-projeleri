using KafeProject.Models.Table;
using Microsoft.AspNetCore.Mvc;


namespace KafeProject.Controllers
{
    public class TableController : Controller
    {
        private readonly HttpClient _httpClient;

        public TableController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7177/api/"); // senin API adresin
        }

        public async Task<IActionResult> Index()
        {
            var items = await _httpClient.GetFromJsonAsync<ApiResponse<List<ResultTable>>>("tables");
            //var tables = items.Data; // Burada artık senin List<ResultTable> var
            return View(items.Data);
        }
    }
}
