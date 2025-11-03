using BookStore.BusinessLayer.Abstract;
using BookStore.EntityLayer.Concreate;
using BookStore.WebApi.Dtos.QuoteDtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuotesController : ControllerBase
    {
        private readonly IQuoteService _quoteService;

        public QuotesController(IQuoteService quoteService)
        {
            _quoteService = quoteService;
        }

        [HttpGet]
        public IActionResult QuoteList()
        {
            var values = _quoteService.TGetAll();
            return Ok(values);
        }

        [HttpGet("GetLastQuote")]
        public IActionResult GetLastQuote()
        {
            var value = _quoteService.TGetLastQuote();
            return Ok(value);
        }

        [HttpPost]
        public IActionResult CreateQuote(CreateQuoteDto createQuoteDto)
        {
            Quote quote = new Quote
            {
                QuoteText = createQuoteDto.QuoteText,
                AuthorName = createQuoteDto.AuthorName
            };
            _quoteService.TAdd(quote);
            return Ok("Söz ekleme işlemi başarılı");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteQuote(int id)
        {
            _quoteService.TDelete(id);
            return Ok("Söz silme işlemi başarılı");
        }

        [HttpPut]
        public IActionResult UpdateQuote(UpdateQuoteDto updateQuoteDto)
        {
            Quote quote = new Quote
            {
                QuoteId = updateQuoteDto.QuoteId,
                QuoteText = updateQuoteDto.QuoteText,
                AuthorName = updateQuoteDto.AuthorName
            };
            _quoteService.TUpdate(quote);
            return Ok("Söz güncelleme işlemi başarılı");
        }

        [HttpGet("{id}")]
        public IActionResult GetQuote(int id)
        {
            var value = _quoteService.TGetById(id);
            return Ok(value);
        }
    }
}