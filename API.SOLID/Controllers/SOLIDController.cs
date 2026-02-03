using BM.SOLID.Interfaces;
using DT.SOLID;
using Microsoft.AspNetCore.Mvc;

namespace API.SOLID.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SOLIDController : ControllerBase
    {
        private readonly ICRUD<Product> _crud;
        public SOLIDController(ICRUD<Product> crud)
        {
            _crud = crud;
        }

        [HttpPost()]
        public IActionResult CreateProduct([FromBody] Product product)
        {

            string response = _crud.Create(product);
            return Ok(response);
        }

        [HttpDelete("DeleteProduct/{idProduct}")]
        public IActionResult DeleteProduct(int idProduct)
        {

            _crud.Delete(idProduct);
            return Ok();
        }
    }
}
