using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Mail;

namespace BookStore.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MailsController : ControllerBase
    {
        [HttpPost("Send")]
        public IActionResult Send([FromBody] MailRequestDto model)
        {
            try
            {
                var message = new MailMessage();
                message.From = new MailAddress("seninmailin@gmail.com", "BookStore Admin");
                message.To.Add(model.To);
                message.Subject = model.Subject;
                message.Body = model.Body;
                message.IsBodyHtml = true;

                var smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.EnableSsl = true;
                smtp.Credentials = new NetworkCredential("seninmailin@gmail.com", "uygulama-sifresi");
                smtp.Send(message);

                return Ok("Mail gönderildi");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }

    public class MailRequestDto
    {
        public string To { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
    }
}
