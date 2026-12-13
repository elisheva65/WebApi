using AutoMapper;
using DTOs;
using Microsoft.AspNetCore.Mvc;
using Repository;
using Repository.Models;
using Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        ICategoryService classService;
        IMapper mapper;
        public CategoryController(ICategoryService classService, IMapper mapper)
        {
            this.classService= classService;
            this.mapper = mapper;
        }


        // GET: api/<CategoryController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> Get()
        {
            IEnumerable<Category> categories = await classService.GetCategories();
            var categoryDto = mapper.Map<List<Category>, List<CategoryDto>>((List<Category>)categories);
            //var categoryDto= categories.Select(category=>new CategoryDto(category.CategoryName)).ToList();
            if (categoryDto == null)
                return NotFound();
            return Ok(categoryDto);
        }


    }
}
