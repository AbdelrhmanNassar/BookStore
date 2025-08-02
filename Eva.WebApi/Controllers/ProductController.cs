using Asp.Versioning;
using Eva.Domain._Entities;
using Eva.Services.Dto_s;
using Eva.Services.ProductServices.Interfaces;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Eva.WebApi.Controllers
{
    [Route("api/v{version:apiVersion}/{Controller}")]
    [ApiController]
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    public class ProductController : ControllerBase
    {
        public IProductService ProductService { get; }

        public ProductController(IProductService productService)
        {
            ProductService = productService;
        }
        // GET: api/<ProductController>
        [HttpGet("GetAll")]
        [MapToApiVersion("1.0")]
        [ResponseCache(Duration = 60)]
        public IEnumerable<ProductDto> Get()
        {
            return ProductService.GetAll();
        }
        // GET: api/<ProductController>
        [HttpGet("GetAll")]
        [MapToApiVersion("2.0")]
        public string Getv2()
        {
            return "Soon!";
        }

        // GET api/<ProductController>/5
        [HttpGet("GetById/{id}")]
        public Product GetAll(int id)
        {
            return ProductService.GetById(id);
        }

        // POST api/<ProductController>
        [HttpPost("Add")]
        public void Add([FromBody] Product product)
        {
            ProductService.Add(product);
        }

        // PUT api/<ProductController>/5
        [HttpPut("Update/{id}")]
        public void Update(int id, [FromBody] Product value)
        {
            if (value != null && ModelState.IsValid)
            {
                value.Id = id;
                ProductService.Update(value);
            }


        }
        // PUT api/<ProductController>/5
        [HttpPatch("UpdateFields/{id}")]
        public  async Task<IActionResult> UpdateFields(int id, [FromBody] JsonPatchDocument<Product> value)
        {
            if (value != null && ModelState.IsValid)
            {
                var product = await ProductService.PatchProductAsync(id,value);

                if (product)
                {
                    return Ok(product);
                }
                else
                    return NotFound();
            }
            else
                return NotFound();

        }

        // DELETE api/<ProductController>/5
        [HttpDelete("Delete/{id}")]
        public void Delete(int id)
        {
            ProductService.Delete(id);
        }
    }
}
