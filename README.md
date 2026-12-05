#  Control de Producción "Hora por Hora" — Backend API

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=flat-square&logo=dotnet)
![SQL Server](https://img.shields.io/badge/SQL%20Server-Stored%20Procedures-CC2927?style=flat-square&logo=microsoftsqlserver)
![JWT](https://img.shields.io/badge/Auth-JWT%20%2B%20API%20Key-000000?style=flat-square&logo=jsonwebtokens)
![License](https://img.shields.io/badge/Estado-En%20Desarrollo-2EA44F?style=flat-square)

API RESTful desarrollada en **C# (.NET 10)** y **Microsoft SQL Server** para automatizar el registro operativo "Hora por Hora" en líneas de manufactura. El sistema reemplaza el llenado manual en piso, centralizando el cálculo de eficiencia, el descuento por tiempos muertos, el control de muestreo de calidad y la trazabilidad por usuario y rol.

---

##  Características Principales y Reglas de Negocio

* **Cálculo Automático de Eficiencia:** Ajuste dinámico de la meta horaria descontando minutos de paro e integrando tanto piezas buenas (`cantidad_real`) como muestras retiradas por laboratorio/auditoría (`piezas_calidad`).
* **Protección de Integridad Histórica:** Al actualizar el estándar de producción de una línea, la nueva meta aplica únicamente a bloques horarios futuros, congelando el estándar con el que fueron trabajadas las horas anteriores.
* **Control de Asignaciones y Préstamos:** Gestión de personal titular por línea y soporte para **líderes prestados** con fecha de vencimiento automática (`es_prestamo`, `fecha_fin`).
* **Indicadores de Seguridad y Calidad:** Registro booleano (`✓` / `✗`) por hora y celda con soporte para observaciones de incidentes, consolidando alertas a nivel línea.
* **Procesamiento en Base de Datos:** Lógica transaccional delegada a **Procedimientos Almacenados (Stored Procedures)** con manejo de transacciones y códigos de error controlados (`THROW 50001 - 50003`).

---

##  Arquitectura y Stack Tecnológico

El proyecto sigue una **arquitectura monolítica en capas (N-Tier)** aplicando los patrones **Repository**, **DTO** e **Inyección de Dependencias (DI)**:

* **Framework:** ASP.NET Core Web API (.NET 10)
* **Acceso a Datos:** `Microsoft.Data.SqlClient` (sin overhead de ORM, ejecución directa de Stored Procedures y lectura múltiple de `ResultSets`)
* **Seguridad:** 
  * Middleware personalizado para validación de `X-Api-Key`
  * Autenticación y autorización basada en roles (`System.IdentityModel.Tokens.Jwt`)
* **Configuración:** Variables de entorno gestionadas con `DotNetEnv`
* **Documentación:** `Microsoft.AspNetCore.OpenApi`

### Estructura del Proyecto
```text
├── ControlProduccion.Api/
│   ├── Controllers/         # Endpoints REST (Auth, Dashboard, Producción)
│   ├── DTOs/                # Contratos de entrada y salida JSON
│   ├── Middlewares/         # Filtro de validación X-Api-Key
│   ├── Repositories/        # Acceso a SQL Server y Stored Procedures
│   ├── Services/            # Generación y firma de tokens JWT
│   ├── .env.example         # Plantilla de variables de entorno
│   └── Program.cs           # Configuración de servicios, CORS y pipeline HTTP
└── Database/
    └── ControlProduccionDB.sql  # Esquema relacional (7 tablas) y Stored Procedures
