# SAP B1 Stock Check

Proyecto dividido en dos partes principales:

1. **sapb1-stock-check** → Librería que contiene la lógica de conexión con Service Layer y servicios de negocio.
2. **sapb1-stock-check-api** → API Web (ASP.NET Web API) que expone los servicios para consultar stock y otros recursos.

---

## 📂 Estructura del proyecto

```
.
├── .gitignore
├── readme.md
├── sapb1-stock-check.sln
│
├── sapb1-stock-check # Proyecto de librería
│ ├── App.config
│ ├── Globals.cs
│ ├── packages.config
│ ├── sapb1-stock-check.csproj
│ ├── ServiceLayerConnection.cs # Manejo de conexiones desde archivo XML
│ │
│ ├── Helpers
│ │ └── Logs.cs # Utilidad de logging
│ │
│ ├── Models
│ │ ├── B1SLLogin.cs # Modelo de login en Service Layer
│ │ ├── B1SLLoginResponse.cs # Respuesta de login
│ │ ├── Item.cs # Modelo original del Item (Service Layer)
│ │ ├── ItemDto.cs # DTO para exponer datos más amigables
│ │ └── SBO.cs # Datos de conexión al entorno SAP
│ │
│ ├── Services
│ ├── ISapRepository.cs
│ ├── ServiceLayerConnector.cs
│ ├── ServiceLayerEndpoint.cs
│ ├── SessionHandler.cs
│ ├── StockService.cs # Lógica para obtener stock
│ └── TransactionService.cs # Manejo de transacciones y sesiones
│
└── sapb1-stock-check-api # Proyecto API Web
├── Global.asax / Global.asax.cs # Configuración ciclo de vida de la API
├── Web.config # Configuración principal
├── Web.*.config # Configs por entorno
│
├── App_Start # Configuración de la API
│ ├── BundleConfig.cs
│ ├── FilterConfig.cs
│ ├── RouteConfig.cs
│ └── WebApiConfig.cs
│
├── Config
│ └── ServiceLayer.config # Conexiones hacia SAP B1 Service Layer
│
├── Controllers
│ ├── HomeController.cs
│ ├── ItemController.cs # Endpoint para consultar stock de ítems
│ └── ValuesController.cs
│
├── Areas/HelpPage # Documentación automática de la API
│
├── Scripts # Dependencias JS (jQuery, Bootstrap)
└── Views # Vistas de prueba y error
```

---

## 🚀 Cómo ejecutar el proyecto

1. Clona el repositorio:

   ```bash
   git clone https://github.com/tu-usuario/sapb1-stock-check.git
   ```

2. Abre la solución en Visual Studio:

   ```bash
   sapb1-stock-check.sln
   ```

3. Configura el archivo sapb1-stock-check-api/Config/ServiceLayer.config con tus credenciales de SAP B1 Service Layer:

```xml
<SBO>
  <add key="SAP_BASE" value="TU_BASE"/>
  <add key="SAP_USUARIO" value="USUARIO"/>
  <add key="SAP_PASSWORD" value="PASSWORD"/>
  <add key="SL_SCHEME" value="https"/>
  <add key="SL_HOST" value="server.domain.com"/>
  <add key="SL_PORT" value="50000"/>
  <add key="SL_BASEPATH" value="b1s/v1"/>
</SBO>
```

4. Ejecuta el proyecto sapb1-stock-check-api.

   La API quedará disponible en http://localhost:puerto/api.

---

📡 Endpoints principales

- `GET /api/item/stock?ps_item=XXXX` → Devuelve el stock de un artículo.

- `GET /help` → Página de ayuda y documentación generada automáticamente.

---

🛠️ Tecnologías usadas

- C# .NET Framework (Web API)

- SAP Business One Service Layer

- log4net para logging

- Bootstrap + jQuery (interfaz de prueba en Views)

---

✨ Próximos pasos

- Implementar más servicios SAP (clientes, órdenes, etc.).

- Mejorar logging centralizado.

- Dockerizar la API para despliegue más simple.

---
