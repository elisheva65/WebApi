using AutoMapper;
using DTOs;
using Entity;
using Microsoft.AspNetCore.Mvc;
using Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        IOrderService classService;
        IMapper mapper;

        public OrderController(IOrderService classService, IMapper mapper)
        {
            this.classService = classService;
            this.mapper = mapper;
        }



        // GET api/<OrderController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDtoGet>> Get(int id)
        {
            var order =await classService.GetOrderById(id);
            var orderDto=mapper.Map<Order,OrderDtoGet>(order);
            return Ok(orderDto);
        }

        // POST api/<OrderController>
        [HttpPost]
        //The assignment asks controller actions to use DTOs (for example OrderDtoPost), not the entity Order
        public async Task<ActionResult<OrderDtoPost>> Post([FromBody] Order order)
        {
            order = await classService.AddOrder(order);
            var orderDto=mapper.Map<Order, OrderDtoPost>(order);
            return CreatedAtAction(nameof(Get), new { id = orderDto.OrderId }, orderDto);
        }

    }
}
