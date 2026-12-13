using AutoMapper;
using DTOs;
using Microsoft.AspNetCore.Mvc;
using Repository.Models;
using Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        IProductService classService;
        IMapper mapper;
        public ProductController(IProductService classService, IMapper mapper)
        {
            this.classService = classService;
            this.mapper = mapper;

        }
        // GET: api/<ProductController>
        [HttpGet]
        public async Task<ActionResult<(List<ProductDto> Items, int TotalCount)>> Get(int position, int skip, string? desc, int?[] categoryids, int minprice, int maxprice)
        {
            (List<Product> Items, int TotalCount) products = await classService.GetProducts(position,skip, desc, categoryids, minprice,maxprice);
            var productDto = mapper.Map<List<Product>,List<ProductDto>>(products.Items);

            if (productDto == null)
                return NotFound();
            return Ok(productDto);
        }


    }
}
