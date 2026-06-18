# Mesa de Ayuda TI

Sistema basico de mesa de ayuda para registrar, consultar, actualizar y dar seguimiento a tickets de soporte de los laboratorios de informatica.

La solucion contiene una API REST en ASP.NET Core, una capa de dominio/negocio reutilizable y una aplicacion Web Blazor Server que consume la API mediante `HttpClient`.

## Tecnologias utilizadas

- C# y ASP.NET Core.
- Blazor Server para la interfaz web.
- Entity Framework Core para acceso a datos.
- SQLite como base de datos local.
- Archivo `.http` para pruebas manuales de la API.

Nota: los proyectos estan configurados actualmente con `TargetFramework` `net10.0`. Para compilar y ejecutar se requiere tener instalado un SDK compatible con .NET 10.
Las indicaciones mencionaban el uso de .NET 8.x pero no uso estricto de esa versin , por ello se toma a la libre esta version que para temas del examen es completamente funcional y estable.

## Estructura de la solucion

```text
MesaAyuda.slnx
src/
  MesaAyuda.Core/
    Ticket.cs
    TicketRequests.cs
    TicketService.cs
    ITicketRepository.cs
    TicketDbContext.cs
  MesaAyuda.Api/
    Program.cs
    EfTicketRepository.cs
    MesaAyuda.Api.http
    mesaayuda.db
    Migrations/
  MesaAyuda.Web/
    Program.cs
    Components/Pages/Home.razor
    appsettings.json
```

### Responsabilidades por capa

- `MesaAyuda.Core`: contiene la entidad `Ticket`, enumeraciones de estado/prioridad, contratos, solicitudes y reglas de negocio.
- `MesaAyuda.Api`: expone endpoints REST, configura EF Core con SQLite y usa el repositorio `EfTicketRepository`.
- `MesaAyuda.Web`: interfaz Blazor Server que consume la API por HTTP. No accede directamente al `DbContext`.

## Modelo principal

La entidad `Ticket` contiene:

| Campo | Descripcion |
| --- | --- |
| `Id` | Identificador unico autogenerado. |
| `Solicitante` | Persona o laboratorio que reporta el problema. |
| `Correo` | Correo de contacto. |
| `Categoria` | Categoria del incidente. |
| `Titulo` | Resumen breve de la solicitud. |
| `Descripcion` | Detalle del problema reportado. |
| `Prioridad` | `Baja`, `Media`, `Alta`, `Critica`. |
| `Estado` | `Abierto`, `EnProceso`, `Cerrado`. |
| `CreadoEn` | Fecha de registro. |
| `CerradoEn` | Fecha de cierre, si aplica. |

## Funcionalidades implementadas

- Registro de nuevos tickets desde la web y desde la API.
- Listado de tickets registrados.
- Consulta de ticket por identificador.
- Actualizacion completa de titulo, descripcion, categoria, prioridad y estado.
- Cambio rapido de estado.
- Eliminacion de tickets.
- Filtros por estado y prioridad.
- Resumen visual de total, abiertos, en proceso y cerrados.
- Indicador visual para tickets abiertos y criticos.
- Mensajes amigables cuando no hay datos o cuando la API no responde.
- Persistencia local con SQLite en `src/MesaAyuda.Api/mesaayuda.db`.

## Puertos utilizados

Para la entrega se recomienda ejecutar con puertos fijos:

| Proyecto | URL local |
| --- | --- |
| API | `http://localhost:5000` |
| Web | `http://localhost:5001` |

Los `launchSettings.json` tambien tienen puertos generados por Visual Studio:

- API HTTP: `http://localhost:5044`
- Web HTTP: `http://localhost:5170`

Sin embargo, los comandos de esta guia usan `5000` y `5001` para que la Web coincida con `ApiBaseUrl`.

## Como ejecutar

Desde la raiz del proyecto:

```cmd
dotnet restore MesaAyuda.slnx
dotnet build MesaAyuda.slnx
```

En una terminal, iniciar la API:

```cmd
dotnet run --project src\MesaAyuda.Api\MesaAyuda.Api.csproj --urls http://localhost:5000
```

En otra terminal, iniciar la Web:

```cmd
dotnet run --project src\MesaAyuda.Web\MesaAyuda.Web.csproj --urls http://localhost:5001
```

Abrir la aplicacion web:

```text
http://localhost:5001
```

La API queda disponible en:

```text
http://localhost:5000/api/tickets
```

## Base de datos

La persistencia se realiza con SQLite y Entity Framework Core.

- Archivo de base de datos incluido: `src/MesaAyuda.Api/mesaayuda.db`.
- Configuracion por defecto: `Data Source=mesaayuda.db`.
- Al iniciar la API se ejecuta `EnsureCreatedAsync()` para asegurar que la base de datos exista.
- Tambien existe carpeta de migraciones en `src/MesaAyuda.Api/Migrations`.

Si se elimina el archivo `mesaayuda.db`, la API lo vuelve a crear al iniciar.

## Endpoints de la API

| Metodo | Ruta | Descripcion |
| --- | --- | --- |
| `GET` | `/api/tickets` | Lista todos los tickets. |
| `GET` | `/api/tickets/{id}` | Consulta un ticket por ID. |
| `POST` | `/api/tickets` | Crea un nuevo ticket. |
| `PUT` | `/api/tickets/{id}` | Actualiza datos del ticket. |
| `PUT` | `/api/tickets/{id}/estado` | Actualiza solo el estado. |
| `DELETE` | `/api/tickets/{id}` | Elimina un ticket. |
| `GET` | `/api/tickets/estado/{estado}` | Filtra por estado. |
| `GET` | `/api/tickets/prioridad/{prioridad}` | Filtra por prioridad. |
| `GET` | `/api/tickets/abiertos` | Lista tickets abiertos o en proceso. |

### Valores numericos usados por la API

Estados:

| Valor | Estado |
| --- | --- |
| `0` | `Abierto` |
| `1` | `EnProceso` |
| `2` | `Cerrado` |

Prioridades:

| Valor | Prioridad |
| --- | --- |
| `0` | `Baja` |
| `1` | `Media` |
| `2` | `Alta` |
| `3` | `Critica` |

## Pruebas de API

El archivo de pruebas se encuentra en:

```text
src/MesaAyuda.Api/MesaAyuda.Api.http
```

Incluye peticiones para:

- Listar tickets.
- Crear tickets de prueba.
- Consultar por ID.
- Validar respuesta `404` para ticket inexistente.
- Actualizar estado.
- Actualizar multiples campos.
- Cerrar ticket.
- Eliminar ticket.
- Filtrar por estado.
- Filtrar por prioridad.
- Listar abiertos o en proceso.
- Probar validacion de solicitante vacio.

## Ejemplos de datos de prueba

Crear un ticket:

```http
POST http://localhost:5000/api/tickets
Content-Type: application/json

{
  "solicitante": "Laboratorio 1",
  "correo": "lab1@institucion.local",
  "titulo": "Sin conexion a internet",
  "descripcion": "Las computadoras del laboratorio no navegan.",
  "categoria": "Red",
  "prioridad": 2
}
```

Actualizar estado a `EnProceso`:

```http
PUT http://localhost:5000/api/tickets/1/estado
Content-Type: application/json

{
  "estado": 1
}
```

Actualizar descripcion y prioridad:

```http
PUT http://localhost:5000/api/tickets/1
Content-Type: application/json

{
  "descripcion": "El tecnico reviso el cableado y queda pendiente validar el switch.",
  "prioridad": 3,
  "estado": 1
}
```

Filtrar tickets criticos:

```http
GET http://localhost:5000/api/tickets/prioridad/3
Accept: application/json
```

## Validaciones y respuestas HTTP

La API controla:

- Solicitante vacio: retorna `400 Bad Request`.
- Titulo vacio: retorna `400 Bad Request`.
- Descripcion vacia: retorna `400 Bad Request`.
- Ticket inexistente al consultar, actualizar o eliminar: retorna `404 Not Found`.
- Creacion correcta: retorna `201 Created`.
- Consulta o actualizacion correcta: retorna `200 OK`.
- Eliminacion correcta: retorna `204 No Content`.

## Problemas encontrados y solucion aplicada

| Problema | Solucion aplicada |
| --- | --- |
| Separar correctamente la logica de negocio de la API. | Se creo `MesaAyuda.Core` con entidad, contratos y `TicketService`; la API solo expone endpoints y delega reglas al servicio. |
| Persistir datos sin depender de memoria temporal. | Se configuro EF Core con SQLite y un repositorio `EfTicketRepository`. |
| Permitir que la Web consuma la API sin acceso directo a datos. | Se configuro un `HttpClient` llamado `MesaAyudaApi` en Blazor Server. |
| Manejar tickets inexistentes. | Los endpoints devuelven `404 Not Found` cuando el ID no existe. |
| Mostrar fallos de conexion o respuestas invalidas en la Web. | La pagina captura excepciones y muestra mensajes de error al usuario. |
| Mantener puertos consistentes durante la entrega. | Se documentaron comandos con `--urls http://localhost:5000` para API y `--urls http://localhost:5001` para Web. |

## Verificacion realizada

Comando de compilacion:

```cmd
dotnet build MesaAyuda.slnx --no-restore
```

Resultado esperado:

```text
Build succeeded.
0 errores.
```

Tambien se verifico el funcionamiento esperado de:

- `GET http://localhost:5000/api/tickets`
- Web en `http://localhost:5001`
