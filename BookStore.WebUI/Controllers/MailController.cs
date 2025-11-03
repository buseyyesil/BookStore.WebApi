using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Mail;

namespace BookStore.WebUI.Controllers
{
    public class MailController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(string receiverMail, string subject, string body)
        {
            try
            {
                // SMTP Ayarları
                SmtpClient smtpClient = new SmtpClient();
                smtpClient.Host = "smtp.gmail.com"; // Gmail SMTP
                smtpClient.Port = 587;
                smtpClient.EnableSsl = true;
                smtpClient.Credentials = new NetworkCredential("buseyesil55@gmail.com", "zqzu zrdw rnrv ggmy");

                // Mail Oluştur
                MailMessage mailMessage = new MailMessage();
                mailMessage.From = new MailAddress("buseyesil55@gmail.com");
                mailMessage.To.Add(receiverMail);
                mailMessage.Subject = subject;
                mailMessage.Body = body;
                mailMessage.IsBodyHtml = true;

                // Mail Gönder
                smtpClient.Send(mailMessage);

                TempData["Success"] = "Mail başarıyla gönderildi!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Mail gönderilirken hata oluştu: " + ex.Message;
                return View();
            }
        }
    }
}