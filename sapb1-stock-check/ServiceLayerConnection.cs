using log4net;
using sapb1_stock_check.Models;
using sapb1_stock_check.Services;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace sapb1_stock_check
{
    public class ServiceLayerConnection
    {
        private static readonly ILog log = Logs.GetLogger();

        /// <summary>
        /// Establece conexión al Service Layer usando el primer SBO del archivo XML
        /// y guarda el token en Globals.Token_SL.
        /// </summary>
        public static void ConnectAndSaveToken(string filePath)
        {
            try
            {
                // Obtener el primer SBO
                SBO sbo = ObtenerPrimerSBO(filePath);
                if (sbo == null)
                {
                    log.Error("No se encontró ninguna configuración de SBO en el archivo XML.");
                    return;
                }

                // Crear conexión
                TransactionService cls_slTransactions = new ServiceLayerEndpoint
                {
                    gl_Scheme = sbo.SL_SCHEME,
                    gl_Host = sbo.SL_HOST,
                    gl_Port = sbo.SL_PORT,
                    gl_Path = sbo.SL_BASEPATH,
                    gl_companyDb = sbo.SAP_BASE,
                    gl_username = sbo.SAP_USUARIO,
                    gl_password = sbo.SAP_PASSWORD
                };

                // Guardar el token global
                Globals.Token_SL = cls_slTransactions.SessionId;

                log.Info($"Conexión establecida con {sbo.SAP_BASE} ✅. Token guardado.");
            }
            catch (Exception ex)
            {
                log.Error("Error al conectar al Service Layer", ex);
            }
        }
        public static SBO ObtenerPrimerSBO(string filePath)
        {
            try
            {
                XDocument xmlDoc = XDocument.Load(filePath);

                var sboElement = xmlDoc.Descendants("SBO").FirstOrDefault();
                if (sboElement == null) return null;

                SBO sbo = new SBO();
                foreach (var addElement in sboElement.Elements("add"))
                {
                    string key = (string)addElement.Attribute("key");
                    string value = (string)addElement.Attribute("value");

                    switch (key)
                    {
                        case "SAP_SERVIDOR": sbo.SAP_SERVIDOR = value; break;
                        case "SAP_BASE": sbo.SAP_BASE = value; break;
                        case "SAP_TIPO_BASE": sbo.SAP_TIPO_BASE = value; break;
                        case "SAP_DBUSUARIO": sbo.SAP_DBUSUARIO = value; break;
                        case "SAP_DBPASSWORD": sbo.SAP_DBPASSWORD = value; break;
                        case "SAP_USUARIO": sbo.SAP_USUARIO = value; break;
                        case "SAP_PASSWORD": sbo.SAP_PASSWORD = value; break;
                        case "SL_SCHEME": sbo.SL_SCHEME = value; break;
                        case "SL_PORT": sbo.SL_PORT = value; break;
                        case "SL_HOST": sbo.SL_HOST = value; break;
                        case "SL_BASEPATH": sbo.SL_BASEPATH = value; break;
                    }
                }
                return sbo;
            }
            catch (Exception ex)
            {
                log.Error("Error al leer el archivo de configuración XML", ex);
                throw;
            }
        }
    }
}
