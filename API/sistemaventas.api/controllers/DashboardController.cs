using Microsoft.AspNetCore.Mvc;

using sistemaventas.bll;
using sistemaventas.dto;

namespace sistemaventaapi
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly IDashBoardService _DashBoardServicio;

        public DashboardController(IDashBoardService DashBoardServicio)
        {
            _DashBoardServicio = DashBoardServicio;

        }

        [HttpGet]
        [Route("Resumen")]
        public async Task<IActionResult> Resumen()
        {
            var rsp = new Response<DashBoardDTO>();

            try
            {
                rsp.status = true;
                rsp.value = await _DashBoardServicio.Resumen();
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
