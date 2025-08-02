using Eva.Domain._Entities;
using Eva.Services.CategoryServices.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Eva.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryServices categoryServices;

        public CategoryController(ICategoryServices categoryServices)
        {
            this.categoryServices = categoryServices;
        }
        // GET: api/<CategoryController>
        [HttpGet("GetProducts")]
        public IEnumerable<Categories> Get([FromQuery]int pageSize , [FromQuery] int pageNumber)
        {
            return categoryServices.GetAll(pageSize,pageNumber);
        }

        // GET api/<CategoryController>/5
        [HttpGet("{id:int}")]
        public Categories Get(int id)
        {
          return categoryServices.GetById(id);
        }

        // POST api/<CategoryController>
        [HttpPost("AddCategory")]
        public void Post([FromBody] Categories value)
        {
            categoryServices.Add(value);
        }

        // PUT api/<CategoryController>/5
        [HttpPut("update/{id:int}")]
        public void Put(int id , [FromBody] Categories value)
        {
            value.Id = id;
            categoryServices.Update(value);
        }

        // DELETE api/<CategoryController>/5
        [HttpDelete("Delete/{id}")]
        public void Delete(int id)
        {
            categoryServices.Delete(id);
        }
    }
}
