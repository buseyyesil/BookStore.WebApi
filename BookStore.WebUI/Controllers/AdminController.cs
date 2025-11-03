using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using BookStore.WebUI.Dtos.ProductDtos;
using BookStore.WebUI.Dtos.CategoryDtos;
using BookStore.WebUI.Dtos.QuoteDtos;
using BookStore.WebUI.Dtos.UserEmailDtos;
using System.Text;

namespace BookStore.WebUI.Controllers
{
    public class AdminController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AdminController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();

         
            var productResponse = await client.GetAsync("https://localhost:7024/api/Products");
            if (productResponse.IsSuccessStatusCode)
            {
                var jsonData = await productResponse.Content.ReadAsStringAsync();
                var products = JsonConvert.DeserializeObject<List<ResultProductDto>>(jsonData);
                ViewBag.TotalBooks = products?.Count ?? 0;

            
                ViewBag.TotalRevenue = products?.Sum(p => p.ProductPrice) ?? 0;

               
                ViewBag.LowStock = products?.Count(p => p.ProductStock < 30) ?? 0;
            }
            else
            {
                ViewBag.TotalBooks = 0;
                ViewBag.TotalRevenue = 0;
                ViewBag.LowStock = 0;
            }

          
            var categoryResponse = await client.GetAsync("https://localhost:7024/api/Categories");
            if (categoryResponse.IsSuccessStatusCode)
            {
                var jsonData = await categoryResponse.Content.ReadAsStringAsync();
                var categories = JsonConvert.DeserializeObject<List<ResultCategoryDto>>(jsonData);
                ViewBag.TotalCategories = categories?.Count ?? 0;
            }
            else
            {
                ViewBag.TotalCategories = 0;
            }

            
            var quoteResponse = await client.GetAsync("https://localhost:7024/api/Quotes");
            if (quoteResponse.IsSuccessStatusCode)
            {
                var jsonData = await quoteResponse.Content.ReadAsStringAsync();
                var quotes = JsonConvert.DeserializeObject<List<ResultQuoteDto>>(jsonData);
                ViewBag.TotalQuotes = quotes?.Count ?? 0;
            }
            else
            {
                ViewBag.TotalQuotes = 0;
            }

            
            var emailResponse = await client.GetAsync("https://localhost:7024/api/UserEmails");
            if (emailResponse.IsSuccessStatusCode)
            {
                var jsonData = await emailResponse.Content.ReadAsStringAsync();
                var emails = JsonConvert.DeserializeObject<List<ResultUserEmailDto>>(jsonData);
                ViewBag.Subscribers = emails?.Count ?? 0;
            }
            else
            {
                ViewBag.Subscribers = 0;
            }

     
            ViewBag.TotalOrders = 156;
            ViewBag.TodaySales = 12;
            ViewBag.MonthSales = 345;
            ViewBag.NewMembers = 28;
            ViewBag.PendingOrders = 8;
            ViewBag.BestSeller = "Nietzsche Ağladığında";

            return View();
        }
        

    }
}