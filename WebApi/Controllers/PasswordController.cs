using Microsoft.AspNetCore.Mvc;
using Services;
using Zxcvbn;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PasswordController : ControllerBase
    {
        IPasswordService passwordService;

        public PasswordController(IPasswordService passwordService)
        {
            this.passwordService = passwordService;
        }



        // POST api/<PasswordController>
        [HttpPost]
        //The assignment asks controller actions to use DTOs (for example PasswordScoreDto), not the plain model Result
        public ActionResult<Result> Post([FromBody] string pass)
        {
            
            return Ok(passwordService.GetStrongPassword(pass));

        }


    }
}
