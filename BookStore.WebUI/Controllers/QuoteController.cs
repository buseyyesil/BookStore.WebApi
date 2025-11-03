using BookStore.WebUI.Dtos.QuoteDtos;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace BookStore.WebUI.Controllers
{
    public class QuoteController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public QuoteController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> QuoteList()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7024/api/Quotes");

            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultQuoteDto>>(jsonData);
                return View(values);
            }
            return View();
        }

       
        [HttpGet]
        public IActionResult CreateQuote()
        {
            return View();
        }

        
        [HttpPost]
        public async Task<IActionResult> CreateQuote(CreateQuoteDto createQuoteDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(createQuoteDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PostAsync("https://localhost:7024/api/Quotes", stringContent);

            if (responseMessage.IsSuccessStatusCode)
            {
                TempData["Success"] = "Söz başarıyla eklendi!";
                return RedirectToAction("QuoteList");
            }

            ViewBag.Error = "Söz eklenirken hata oluştu!";
            return View();
        }

        
        public async Task<IActionResult> DeleteQuote(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync("https://localhost:7024/api/Quotes/" + id);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Söz başarıyla silindi!";
            }
            else
            {
                TempData["Error"] = "Silme işlemi başarısız!";
            }

            return RedirectToAction("QuoteList");
        }

        
        [HttpGet]
        public async Task<IActionResult> UpdateQuote(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7024/api/Quotes/" + id);

            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var value = JsonConvert.DeserializeObject<UpdateQuoteDto>(jsonData);
                return View(value);
            }

            return RedirectToAction("QuoteList");
        }

      
        [HttpPost]
        public async Task<IActionResult> UpdateQuote(UpdateQuoteDto updateQuoteDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateQuoteDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PutAsync("https://localhost:7024/api/Quotes", stringContent);

            if (responseMessage.IsSuccessStatusCode)
            {
                TempData["Success"] = "Söz başarıyla güncellendi!";
                return RedirectToAction("QuoteList");
            }

            ViewBag.Error = "Güncelleme sırasında hata oluştu!";
            return View();
        }
    }
}