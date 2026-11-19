# RestoSoft

![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-5C2D91?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-ASP.NET%20Web%20Forms-239120)
![SignalR](https://img.shields.io/badge/SignalR-2.4.3-orange)
![SQL Server](https://img.shields.io/badge/SQL%20Server-Base%20de%20datos-CC2927?logo=microsoftsqlserver&logoColor=white)
![jQuery](https://img.shields.io/badge/jQuery-3.7.1-0769AD?logo=jquery&logoColor=white)
![Visual Studio](https://img.shields.io/badge/Visual%20Studio-2019%20%2F%202022-5C2D91?logo=visualstudio&logoColor=white)

**Repositorio oficial de la App RestoSoft (v1)** — sistema de gestión integral para restaurantes desarrollado como aplicación web ASP.NET con arquitectura en capas. Cubre el ciclo completo de operación del restaurante: mesas, reservas, pedidos, cocina, inventario, proveedores, empleados, pagos, facturación e informes.

## Descripción general

RestoSoft es una aplicación web dirigida al personal de un restaurante, con vistas diferenciadas según el rol de cada empleado (administrador, mesero y cocinero). El sistema gestiona desde la reserva de una mesa hasta la generación de la factura, pasando por la toma del pedido, su despacho a cocina y el control de insumos del inventario.

La versión 1 está construida sobre **ASP.NET Web Forms** con C# y sigue una arquitectura clásica en capas (`Modelo` → `Datos` → `Logica` → `Vista`), accediendo a una base de datos **SQL Server** mediante ADO.NET. Las actualizaciones de mesas y pedidos se comunican en tiempo real a todos los clientes conectados gracias a **SignalR**, lo que permite que cocina y salón trabajen sincronizados sin recargar la página.

Este repositorio forma parte del ecosistema **RestoSoft-Team**: la v1 corresponde al monolito funcional estable, mientras que la v2 se está desarrollando con una arquitectura desacoplada (API REST en Java + frontend de plantillas HTML/JS). Consulta la sección [Estado del proyecto](#estado-del-proyecto-y-evolución) para más detalle.

## Módulos funcionales

| Módulo | Descripción | Páginas principales |
| --- | --- | --- |
| Autenticación | Login de empleados, registro, edición y recuperación de contraseña por correo | `loginEmpleado`, `registroEmpleado`, `editarEmpleado`, `CambioContraseña` |
| Mesas y reservas | Gestión de mesas con estados, reservas por cliente y listado de reservas | `OpcionesMesas`, `ReservacionMesas`, `ListaReservas` |
| Pedidos | Toma de pedidos por mesa con detalle de platos | `PedidosMesas`, `PedidoPlatos` |
| Cocina | Vista de cocina para despachar los pedidos entrantes | `CocineroPage`, `PlatoVistaCosina` |
| Menú | Administración de platos y categorías (alta y modificación) | `MenuPlatos`, `AgregarPlato`, `CambioPlato` |
| Inventario | Control de insumos e inventario con movimientos detallados | `InventarioInsumos` |
| Proveedores | Administración de proveedores | `MenuProveedores` |
| Pagos y facturación | Tipos de pago, confirmación y generación de facturas | `TipoPagos`, `ConfirmacionPago`, `GenerarFactura` |
| Personal | Empleados, roles, horarios y control de asistencia | `RgEmpleado`, `asistencia` |
| Informes | Reportes RDLC con ReportViewer: cocina, facturas, horarios e insumos | `Informes/Vinfor/*` |
| Tiempo real | Notificación en vivo del estado de mesas y llegada de pedidos | `Hubs/MesaHub` |

## Arquitectura

El proyecto sigue una arquitectura en capas donde cada carpeta del proyecto corresponde a una responsabilidad bien definida:

```text
Vista  (.aspx + Master Pages + jQuery)      Interfaz por rol (Admin, Mesero, Cocinero)
  │
  ▼
Logica  (Cl*L.cs)                           Reglas de negocio
  │
  ▼
Datos  (Cl*D.cs + ClConexion)               Acceso a datos con ADO.NET
  │
  ▼
SQL Server                                  Base de datos del restaurante

Modelo (Cl*M.cs)  Entidades compartidas por todas las capas

Hubs/MesaHub (SignalR)  Actualizaciones en vivo de mesas y pedidos
```

- **Modelo**: entidades del dominio (mesas, pedidos, reservas, platos, insumos, empleados, facturas, etc.).
- **Datos**: clases de acceso a datos con `SqlConnection`/ADO.NET; la cadena de conexión se configura en `Datos/ClConexion.cs`.
- **Logica**: encapsula las reglas de negocio y actúa como intermediaria entre Datos y Vista.
- **Vista**: páginas Web Forms (`.aspx`) con Master Pages (`Administracion.Master`, `PedidoMesa.Master`), hojas de estilos propias e informes RDLC.
- **Hubs**: `MesaHub` implementa SignalR 2.4.3; cada empleado se une a un grupo por su `idEmpleado`, y los eventos `ActualizarMesa` y `NuevoPedido` sincronizan a todos los clientes conectados.
- **Startup / Global.asax**: arranque OWIN con `app.MapSignalR()` y ciclo de vida de la aplicación.

## Tecnologías

| Tecnología | Uso en el proyecto |
| --- | --- |
| .NET Framework 4.7.2 | Plataforma de la aplicación |
| ASP.NET Web Forms (C#) | Interfaz web y ciclo de vida del servidor |
| SignalR 2.4.3 + OWIN | Comunicación en tiempo real (mesas y pedidos) |
| SQL Server (ADO.NET) | Persistencia de datos |
| ReportViewer (RDLC) | Informes de cocina, facturas, horarios e insumos |
| jQuery 3.7.1 | Interacción en el cliente |
| NuGet | Gestión de dependencias (`packages.config`) |

## Roles de usuario

| Rol | Página de inicio | Alcance |
| --- | --- | --- |
| Administrador | `AdminPage.aspx` | Acceso completo: personal, inventario, menú, proveedores, informes y configuración |
| Mesero | `MeseroPage.aspx` | Operación de salón: mesas, reservas y pedidos asignados |
| Cocinero | `CocineroPage.aspx` | Vista de cocina: pedidos entrantes y su despacho |

El rol se valida en el login mediante `idRol` (1 = Administrador, 2 = Mesero, 3 = Cocinero) y cada sesión redirige automáticamente a la página correspondiente.

## Estructura del proyecto

```text
AppRestoSoft/
├── AppRestoSoft.sln                # Solución de Visual Studio
├── packages/                       # Paquetes NuGet restaurados
└── AppRestoSoft/                   # Proyecto ASP.NET
    ├── Modelo/                     # Entidades del dominio (Cl*M.cs)
    ├── Datos/                      # Acceso a datos y conexión SQL (Cl*D.cs, ClConexion.cs)
    ├── Logica/                     # Reglas de negocio (Cl*L.cs)
    ├── Vista/                      # Páginas .aspx, Master Pages, CSS e imágenes
    │   └── Informes/
    │       ├── Diseñador/          # Informes RDLC (cocina, factura, horarios, insumos)
    │       ├── Tablas/             # DataSets tipados para los informes
    │       └── Vinfor/             # Páginas que renderizan los reportes
    ├── Hubs/                       # MesaHub (SignalR)
    ├── Scripts/                    # jQuery 3.7.1 y jquery.signalR-2.4.3
    ├── Properties/                 # Metadatos del ensamblado y perfiles de publicación
    ├── Global.asax(.cs)            # Ciclo de vida de la aplicación
    ├── Startup.cs                  # Arranque OWIN + SignalR
    ├── Web.config                  # Configuración de la aplicación
    └── packages.config             # Dependencias NuGet
```

## Instalación y puesta en marcha

### Requisitos previos

- Windows 10/11 con **Visual Studio 2019 o 2022** y la carga de trabajo *Desarrollo web y ASP.NET*.
- **.NET Framework 4.7.2** (Developer Pack para compilar).
- **SQL Server** (Express o superior) y opcionalmente **SQL Server Management Studio**.
- Git para clonar el repositorio.

### Pasos

1. **Clonar el repositorio**

   ```bash
   git clone https://github.com/RestoSoft-Team/RestoSoft.git
   ```

2. **Abrir la solución** en Visual Studio: `AppRestoSoft/AppRestoSoft.sln`.

3. **Restaurar los paquetes NuGet**: clic derecho sobre la solución → *Restaurar paquetes NuGet* (o simplemente compilar; Visual Studio los restaura automáticamente).

4. **Preparar la base de datos**: crea una base de datos en tu instancia de SQL Server (p. ej. `dbRestosoftN`) con las tablas del modelo de datos. El script de creación no está incluido en este repositorio; coordínalo con el equipo de desarrollo.

5. **Configurar la conexión**: edita la cadena de conexión en `Datos/ClConexion.cs` apuntando a tu instancia de SQL Server.

6. **Compilar y ejecutar**: presiona `F5` (o `Ctrl + F5`) para lanzar la aplicación con IIS Express.

7. **Iniciar sesión** con un empleado registrado: el sistema redirige automáticamente según el rol (administrador, mesero o cocinero).

## Estado del proyecto y evolución

| Versión | Estado | Descripción |
| --- | --- | --- |
| **v1** (este repositorio) | Estable / mantenimiento | Monolito ASP.NET Web Forms con arquitectura en capas, SignalR e informes RDLC |
| **v2 — API** | En desarrollo activo | [RestoSoft-API](https://github.com/RestoSoft-Team/RestoSoft-API): API REST en Java para reservas multiempresa (SaaS) con multitenancy por subdominio, RBAC, personalización por empresa y notificaciones en tiempo real vía WebSockets |
| **v2 — Frontend** | En desarrollo activo | [RestoSoft-Consumer](https://github.com/RestoSoft-Team/RestoSoft-Consumer): plantillas HTML/CSS/JS que consumen la API REST de la v2 (mesas, reservas, pedidos, cocina, inventario, menú, pagos e informes) |

La dirección del proyecto es la migración gradual del monolito v1 hacia la arquitectura desacoplada de la v2, separando la API REST del frontend y habilitando el modelo SaaS multiempresa.

### Próximos pasos

- Incluir un script SQL con la creación de la base de datos y datos semilla para facilitar nuevas instalaciones.
- Incorporar pruebas automatizadas e integración continua.

## Ecosistema RestoSoft-Team

| Repositorio | Descripción | Stack principal |
| --- | --- | --- |
| [RestoSoft](https://github.com/RestoSoft-Team/RestoSoft) (este repo) | App oficial de gestión v1 | C# / ASP.NET Web Forms / SQL Server |
| [RestoSoft-API](https://github.com/RestoSoft-Team/RestoSoft-API) | API REST para RestoSoft v2 | Java |
| [RestoSoft-Consumer](https://github.com/RestoSoft-Team/RestoSoft-Consumer) | Consumo de la API v2 (plantillas frontend) | HTML5 / CSS3 / JavaScript |

Visita la organización: [github.com/RestoSoft-Team](https://github.com/RestoSoft-Team)
