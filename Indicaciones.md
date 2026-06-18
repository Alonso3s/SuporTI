# 📋 Requerimientos del Examen Práctico: Mesa de Ayuda TI

[cite_start]Este documento detalla las especificaciones, alcances y rúbrica de evaluación para el desarrollo del sistema básico de Mesa de Ayuda TI para los laboratorios de informática[cite: 4].

---

## 🛠️ Tecnología Base
* [cite_start]**Lenguaje:** C# / .NET 8 [cite: 6]
* [cite_start]**Arquitectura:** Solución basada en arquitectura por capas [cite: 4]
* [cite_start]**Backend:** ASP.NET Core Web API [cite: 6]
* [cite_start]**Frontend:** Blazor Server [cite: 6]
* [cite_start]**Persistencia:** Entity Framework Core y SQLite [cite: 6]

---

## 🏗️ Estructura de la Solución (Arquitectura)
[cite_start]El código debe mantener una estricta separación de responsabilidades[cite: 124]:
1. [cite_start]**Capa de Modelos/Dominio:** Definición de entidades[cite: 9, 77].
2. [cite_start]**Capa de Servicios/Negocio:** Lógica y validaciones de negocio[cite: 9, 77].
3. [cite_start]**Capa de Repositorio/Controlador:** Acceso a datos y exposición de la API[cite: 77].
4. [cite_start]**Capa de Presentación:** Interfaz web que consume la API (No debe acceder directamente al DbContext)[cite: 62, 122, 124].

---

## 📊 Modelo de Datos Sugerido (`Ticket`)
[cite_start]La entidad principal debe contener al menos los siguientes campos[cite: 43, 44, 45]:

| Campo | Tipo sugerido | Descripción / Opciones permitidas |
| :--- | :--- | :--- |
| `Id` | `int` | [cite_start]Identificador único [cite: 45] |
| `Titulo` | `string` | [cite_start]Resumen breve del problema [cite: 45] |
| `Descripcion` | `string` | [cite_start]Detalle de la solicitud [cite: 45] |
| `Categoria` | `string` | [cite_start]`Hardware`, `Software`, `Red`, `Acceso`, `Otro` [cite: 45] |
| `Prioridad` | `string` | [cite_start]`Baja`, `Media`, `Alta`, `Crítica` [cite: 45] |
| `Estado` | `string` | [cite_start]`Abierto`, `En proceso`, `Resuelto`, `Cerrado` [cite: 45] |
| `Solicitante` | `string` | [cite_start]Nombre de quien reporta [cite: 45] |
| `FechaRegistro` | `DateTime` | [cite_start]Fecha de creación del ticket [cite: 45] |

---

## ⚙️ Requerimientos del Backend (API REST)

### [cite_start]Endpoints Mínimos [cite: 48, 49]
* [cite_start]`GET /api/tickets` - Listar todos los tickets[cite: 49].
* [cite_start]`GET /api/tickets/{id}` - Consultar un ticket por ID[cite: 49].
* [cite_start]`POST /api/tickets` - Crear un nuevo ticket[cite: 49].
* [cite_start]`PUT /api/tickets/{id}` - Actualizar un ticket existente[cite: 49].
* [cite_start]`DELETE /api/tickets/{id}` - Eliminar un ticket[cite: 49].

### [cite_start]Endpoints Adicionales Sugeridos [cite: 50, 51, 52]
* [cite_start]`GET /api/tickets/estado/{estado}` - Filtrar tickets por estado[cite: 51].
* [cite_start]`GET /api/tickets/prioridad/{prioridad}` - Filtrar tickets por prioridad[cite: 51].
* [cite_start]`GET /api/tickets/abiertos` - Mostrar solo tickets abiertos o en proceso[cite: 52].

### [cite_start]🛑 Validaciones Mínimas (La API debe rechazar o controlar) [cite: 53, 54]
- [ ] [cite_start]Título vacío[cite: 55].
- [ ] [cite_start]Solicitante vacío[cite: 56].
- [ ] [cite_start]Prioridad fuera de las opciones permitidas[cite: 57].
- [ ] [cite_start]Estado fuera de las opciones permitidas[cite: 58].
- [ ] [cite_start]Búsqueda de tickets inexistentes (retornar HTTP 404)[cite: 59, 123].
- [ ] [cite_start]Eliminación de tickets inexistentes (retornar HTTP 404)[cite: 60, 123].
- [cite_start]*Nota:* La API debe retornar respuestas HTTP adecuadas (`200 OK`, `201 Created`, `204 No Content`, `400 BadRequest`, `404 NotFound`)[cite: 123].

---

## 💻 Requerimientos del Frontend (Aplicación Web Blazor)
[cite_start]La aplicación debe consumir la API mediante HTTP (usando un servicio como `HttpClient`)[cite: 62, 100]. [cite_start]La página principal debe mapearse en `/tickets` y cumplir con lo siguiente[cite: 63, 64, 65]:

- [ ] [cite_start]**Tabla de datos:** Listado de los tickets registrados[cite: 66].
- [ ] [cite_start]**Formulario:** Permita la creación de nuevos tickets[cite: 67].
- [ ] [cite_start]**Edición:** Opción para modificar al menos el *estado*, *prioridad* y *descripción*[cite: 68].
- [ ] [cite_start]**Eliminación:** Opción para eliminar o cerrar un ticket[cite: 69].
- [ ] [cite_start]**Filtros:** Búsqueda por texto, estado o prioridad[cite: 70].
- [ ] [cite_start]**UI Informativa:** Indicador visual destacado para tickets **críticos** o **abiertos**[cite: 71].
- [ ] [cite_start]**Control de Vacíos:** Mensaje amigable en pantalla cuando no existan tickets registrados[cite: 72].
- [ ] [cite_start]**Manejo de Errores:** Mensaje de error claro si la API no responde o devuelve una respuesta inválida[cite: 73].

---

## [cite_start]📂 Entregables Obligatorios [cite: 104, 105]

1. [cite_start]**Código Fuente:** Proyecto comprimido o enlace al repositorio funcional que compile sin errores[cite: 106, 126].
2. [cite_start]**Base de Datos:** Archivo de base de datos SQLite o instrucciones claras para generarla mediante migraciones[cite: 120].
3. [cite_start]**Pruebas de API:** Archivo con extensión `.http` con peticiones de prueba para **todos** los endpoints mínimos[cite: 111, 119].
4. [cite_start]**Documentación (`README.md`):** Debe incluir[cite: 112]:
   - [cite_start]Descripción del proyecto[cite: 113].
   - [cite_start]Pasos para ejecutar tanto la API como la Web[cite: 114, 115].
   - [cite_start]Puertos utilizados para la ejecución local[cite: 116].
   - [cite_start]Ejemplos de datos de prueba[cite: 117].
   - [cite_start]Sección de **Problemas encontrados y solución aplicada**[cite: 118].
5. [cite_start]**Capturas de pantalla de evidencia:** [cite: 107]
   - [cite_start]Listado de tickets en la web[cite: 108].
   - [cite_start]Creación de un ticket desde la interfaz web[cite: 109].
   - [cite_start]Actualización de estado o prioridad desde la web[cite: 110].
   - [cite_start]Respuestas JSON exitosas desde el archivo `.http`[cite: 111].

---

## [cite_start]🎯 Rúbrica de Evaluación (Puntaje Total: 100pts) [cite: 129]

* [cite_start]**Cuestionario en Mediación (20 pts):** Evaluación de conceptos teóricos de los módulos[cite: 130].
* [cite_start]**Arquitectura y Organización (10 pts):** Correcta separación de proyectos, carpetas, clases y responsabilidades de capas[cite: 130].
* [cite_start]**API REST (20 pts):** Implementación total de endpoints mínimos con respuestas HTTP e integración con archivo `.http`[cite: 130].
* **Persistencia con EF Core y SQLite (15 pts):** Configuración de DbContext, DbSet y generación automatizada de la BD. [cite_start]*Se penaliza depender de datos temporales sin una justificación válida para la entrega final*.
* [cite_start]**Reglas de Negocio y Validaciones (10 pts):** Control estricto de datos inválidos, estados, prioridades y IDs inexistentes.
* [cite_start]**Aplicación Web (15 pts):** Consumo HTTP correcto, UI funcional con tablas, formularios, filtros y actualizaciones visuales.
* [cite_start]**Evidencias y Documentación (10 pts):** README completo, capturas de pantalla y archivos de pruebas funcionales.