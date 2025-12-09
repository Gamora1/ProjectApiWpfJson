using Microsoft.AspNetCore.Mvc;
using DemoAPI.Model;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace DemoAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        [HttpGet("ProductList")]
        public ActionResult<List<Product>> GetProductList()
        {
            var product_list= JsonCl.GetProduct().ToList();
            return Ok(product_list);
        }
    }
}
