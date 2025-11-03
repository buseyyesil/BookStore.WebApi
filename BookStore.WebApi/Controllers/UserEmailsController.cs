using BookStore.BusinessLayer.Abstract;
using BookStore.EntityLayer.Concreate;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserEmailsController : ControllerBase
    {
        private readonly IUserEmailService _userEmailService;

        public UserEmailsController(IUserEmailService userEmailService)
        {
            _userEmailService = userEmailService;
        }

        [HttpGet]
        public IActionResult UserEmailList()
        {
            var values = _userEmailService.TGetAll();
            return Ok(values);
        }

        [HttpPost]
        public IActionResult Subscribe(UserEmail userEmail)
        {
            _userEmailService.TAdd(userEmail);
            return Ok("Bültene başarıyla abone oldunuz!");
        }

        [HttpDelete]
        public IActionResult DeleteUserEmail(int id)
        {
            _userEmailService.TDelete(id);
            return Ok("E-posta silme işlemi başarılı");
        }
    }
}