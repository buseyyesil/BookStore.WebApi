namespace BookStore.WebApi.Dtos.QuoteDtos
{
    public class UpdateQuoteDto
    {
        public int QuoteId { get; set; }
        public string QuoteText { get; set; }
        public string AuthorName { get; set; }
    }
}