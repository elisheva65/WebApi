using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Services;
//using Entity;
using Repository.Models;
using AutoMapper;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        IUserService classService;
        IMapper mapper;

        public UsersController(IUserService classService, IMapper mapper)
        {
            this.classService = classService;
            this.mapper = mapper;
        }
        // GET: api/<Users>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<Users>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> Get(int id)
        {
            var user =await classService.GetById(id);
            if (user == null)
                return NotFound();
            return Ok(user);
        }
        string filePath = "file.txt";



        // POST api/<Users>
        [HttpPost]
        public async Task<ActionResult<User>> Post([FromBody] User user)
        {
           user= await classService.AddUser(user);
            return CreatedAtAction(nameof(Get), new { id = user.Id }, user);
        }

        [HttpPost("login")]
        public async Task<ActionResult<User>> Post([FromBody] UserLogin loginUser)
        {
            var user =await classService.login(loginUser);
            if (user == null)
                return NotFound();
            return Ok(user);

        }

        // PUT api/<Users>/5
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] User updateUser)
        {
           await classService.UpdateUser(id, updateUser);
            return Ok();

        }

        // DELETE api/<Users>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
