using Microsoft.AspNetCore.Mvc;


using sistemaventas.bll;
using sistemaventas.dto;

namespace sistemaventaapi

{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuController : ControllerBase
    {

        private readonly IMenuService _MenuServicio;

        public MenuController(IMenuService MenuServicio)
        {
            _MenuServicio = MenuServicio;

        }

        [HttpGet]
        [Route("Lista")]
        public async Task<IActionResult> Lista(int idUsuario)
        {
            var rsp = new Response<List<MenuDTO>>();

            try
            {
                rsp.status = true;
                rsp.value = await _MenuServicio.listaMenus(idUsuario);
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
