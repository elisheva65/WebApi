using AutoMapper;
using DTOs;
using Entity;
using Microsoft.AspNetCore.Mvc;
using Services;
using System.Text.Json;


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


        // GET api/<Users>/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<UserDtoGet>> Get(int id)
        {
            var user = await classService.GetById(id);
            if (user == null)
                return NotFound();
            return Ok(mapper.Map<UserDtoGet>(user));
        }



        // POST api/<Users>
        [HttpPost]
        public async Task<ActionResult<UserDtoGet>> Post([FromBody] UserDtoPost userDtoPost)
        {
            User user=mapper.Map<UserDtoPost, User>(userDtoPost);
            user= await classService.AddUser(user);

            UserDtoGet userDTO = mapper.Map<User, UserDtoGet>(user);
            return CreatedAtAction(nameof(Get), new { id = user.Id }, userDTO);
        }

        [HttpPost("login")]
        public async Task<ActionResult<UserDtoGet>> Post([FromBody] UserLoginDto loginUserDto)
        {
            UserLogin userLogin = mapper.Map<UserLoginDto, UserLogin>(loginUserDto);
            var user=await classService.login(userLogin);
            if (user == null)
                return NoContent();
            UserDtoGet userDto = mapper.Map<User, UserDtoGet>(user);
            return Ok(userDto);

        }

        // PUT api/<Users>/5
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] UserDtoPost userDtoPost)
        {
            User userUpdate = mapper.Map<UserDtoPost, User>(userDtoPost);
           await classService.UpdateUser(id, userUpdate);
            return Ok();

        }


    }
}
