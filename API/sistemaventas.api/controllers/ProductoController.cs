using Microsoft.AspNetCore.Mvc;


using sistemaventas.bll;
using sistemaventas.dto;
namespace sistemaventaapi
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoController : ControllerBase
    {

        private readonly IProductoService _ProductoServicio;

        public ProductoController(IProductoService ProductoServicio)
        {
            _ProductoServicio = ProductoServicio;

        }
        [HttpGet]
        [Route("Lista")]
        public async Task<IActionResult> Lista()
        {
            var rsp = new Response<List<ProductoDTO>>();

            try
            {
                rsp.status = true;
                rsp.value = await _ProductoServicio.Lista();
            }
            catch (Exception ex)
            {
                rsp.status = false;
                rsp.msg = ex.Message;
            }
            return Ok(rsp);
        }

        [HttpPost]
        [Route("GuardarProducto")]

        public async Task<IActionResult> GuardarProducto([FromBody] ProductoDTO Producto)
        {
            var rsp = new Response<ProductoDTO>();

            try
            {
                rsp.status = true;
                rsp.value = await _ProductoServicio.Crear(Producto);
            }
            catch (Exception ex)
            {
                rsp.status = false;
                rsp.msg = ex.Message;
            }
            return Ok(rsp);
        }

        [HttpPost]
        [Route("EditarProducto")]

        public async Task<IActionResult> EditarProducto([FromBody] ProductoDTO Producto)
        {
            var rsp = new Response<bool>();

            try
            {
                rsp.status = true;
                rsp.value = await _ProductoServicio.Editar(Producto);
            }
            catch (Exception ex)
            {
                rsp.status = false;
                rsp.msg = ex.Message;
            }
            return Ok(rsp);
        }

        [HttpDelete]
        [Route("Eliminar/{idProducto:int}")]
        public async Task<IActionResult> EliminarProducto(int IdProducto)
        {
            var rsp = new Response<bool>();

            try
            {
                rsp.status = true;
                rsp.value = await _ProductoServicio.Eliminar(IdProducto);
            }
            catch (Exception ex)
            {
                rsp.status = false;
                rsp.msg = ex.Message;
            }
            return Ok(rsp);
        }
    }
}

