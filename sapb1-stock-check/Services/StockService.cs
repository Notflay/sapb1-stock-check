using log4net;
using Newtonsoft.Json;
using sapb1_stock_check.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sapb1_stock_check.Services
{
    public class StockService
    {
        private static readonly ILog log = Logs.GetLogger();
        private readonly TransactionService _transactionService;

        /// <summary>
        /// Servicio encargado de gestionar las operaciones relacionadas con el stock en SAP
        /// a través del Service Layer. Permite inicializar la conexión y ejecutar transacciones.
        /// </summary
        public StockService(TransactionService transactionService = null)
        {
            // Si ya pasas una instancia desde afuera, la usa.
            if (transactionService != null)
            {
                _transactionService = transactionService;
            }
            else
            {
                // Si no, se conecta con el primer SBO encontrado en el XML.
                string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Config\\ServiceLayer.config");
                SBO sbo = ServiceLayerConnection.ObtenerPrimerSBO(filePath);

                _transactionService = new ServiceLayerEndpoint
                {
                    gl_Scheme = sbo.SL_SCHEME,
                    gl_Host = sbo.SL_HOST,
                    gl_Port = sbo.SL_PORT,
                    gl_Path = sbo.SL_BASEPATH,
                    gl_companyDb = sbo.SAP_BASE,
                    gl_username = sbo.SAP_USUARIO,
                    gl_password = sbo.SAP_PASSWORD
                };

                Globals.Token_SL = _transactionService.SessionId;
            }
        }

        /// <summary>
        /// Consulta la disponibilidad de stock de un Item en SAP B1 a través de Service Layer.
        /// </summary>
        /// <param name="ps_itemCode">Código del item en SAP.</param>
        public Item Fn_StockDisponible(string ps_itemCode)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ps_itemCode))
                {
                    log.Error("El código de item proporcionado está vacío o nulo.");
                    throw new ArgumentException("El código de item no puede ser vacío o nulo.");
                }

                log.Info($"Consultando disponibilidad de stock para el ItemCode: {ps_itemCode}");

                // Llamada al Service Layer
                var response = _transactionService.GET($"Items('{ps_itemCode}')");

                if (!response.IsSuccessful)
                {
                    log.Error($"Error al consultar stock. Status: {response.StatusCode}, Respuesta: {response.Content}");
                    throw new InvalidOperationException($"No se pudo consultar el stock en SAP B1. {response.StatusDescription}");
                }

                // Mapear el resultado JSON a la entidad Item
                var item = JsonConvert.DeserializeObject<Item>(response.Content);
               

                if (item == null)
                {
                    log.Error("El Service Layer devolvió un objeto nulo al deserializar Item.");
                    throw new InvalidDataException("No se pudo deserializar la respuesta del Service Layer.");
                }

                log.Info($"Stock consultado exitosamente. ItemCode: {item.ItemCode} | Descripción: {item.ItemName}");

                return item;
            }
            catch (Exception ex)
            {
                log.Error("Error interno al consultar stock en SAP B1.", ex);
                throw;
            }
        }
        public ItemDto MapToDto(Item item)
        {
            return new ItemDto
            {
                Codigo = item.ItemCode,
                Nombre = item.ItemName,
                Stock = item.ItemWarehouseInfoCollection?
                    .Select(w => new StockDto
                    {
                        Almacen = w.WarehouseCode,
                        Disponible = w.InStock
                    })
                    .ToList()
            };
        }
    }
}
