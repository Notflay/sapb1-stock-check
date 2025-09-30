using sapb1_stock_check.Services;
using sapb1_stock_check;
using System.Net;
using System;
using System.Web.Http;
using log4net;

namespace STR_SERVICE_INTEGRATION_EAR.Controllers
{
    [RoutePrefix("api/item")]
    public class ObtenerController : ApiController
    {
        private static readonly ILog log = Logs.GetLogger();
        [Route("stock")]
        [HttpGet]
        public IHttpActionResult Get(string ps_item)
        {
            log.Info("API iniciado correctamente.");

            if (string.IsNullOrWhiteSpace(ps_item))
            {
                return BadRequest("El parámetro 'ps_item' es obligatorio.");
            }

            try
            {
                StockService ls_servStock = new StockService();
                var item = ls_servStock.Fn_StockDisponible(ps_item);

                if (item == null)
                {
                    return NotFound(); // 404 cuando el ítem no existe
                }

                var response = ls_servStock.MapToDto(item);
                return Ok(response); // 200 OK con el DTO limpio
            }
            catch (ArgumentException ex)
            {
                // ⚠️ Errores por datos inválidos -> 400
                return Content(HttpStatusCode.BadRequest, new
                {
                    error = "Parámetro inválido",
                    detalle = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                // ⚠️ Errores de negocio -> 409 Conflict
                return Content(HttpStatusCode.Conflict, new
                {
                    error = "Operación inválida",
                    detalle = ex.Message
                });
            }
            catch (Exception ex)
            {
                // ⚠️ Errores inesperados -> 500
                return Content(HttpStatusCode.InternalServerError, new
                {
                    error = "Error interno en el servidor",
                    detalle = ex.Message
                });
            }
        }
    }

}