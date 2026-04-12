using Microsoft.AspNetCore.Mvc;


using sistemaventas.bll;
using sistemaventas.dto;

namespace sistemaventaapi
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriaController : ControllerBase
    {

        private readonly ICategoriaService _CategoriaServicio;

        public CategoriaController(ICategoriaService CategoriaServicio)
        {
            _CategoriaServicio = CategoriaServicio;

        }


        [HttpGet]
        [Route("Lista")]
        public async Task<IActionResult> Lista()
        {
            var rsp = new Response<List<CategoriaDTO>>();

            try
            {
                rsp.status = true;
                rsp.value = await _CategoriaServicio.Lista();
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
