# Sistema de Gestión del Flujo de Contenedores

Aplicación web para la gestión y seguimiento del ciclo de vida de contenedores dentro de un proceso logístico controlado y secuencial.

---

## Descripción general

Esta solución permite administrar y monitorear el recorrido completo de un contenedor, desde su creación hasta su entrega final en bodega, garantizando el cumplimiento estricto de un flujo de pasos definido.

El sistema centraliza la información operativa, registra actividades asociadas a cada etapa del proceso y proporciona una visualización clara del estado actual de cada contenedor.



---

## Funcionalidades principales

- Gestión completa de contenedores 
- Control del flujo de trabajo en pasos consecutivos.
- Registro de subprocesos por cada paso del flujo.
- Indicador visual del progreso del contenedor.
- Interfaz clara para la operación diaria.
- Arquitectura preparada para evolución y escalabilidad.

---

## Arquitectura

La solución está construida sobre una arquitectura en capas inspirada en principios de Clean Architecture:

- **Dominio**  
  Contiene los modelos de negocio y los conceptos centrales del sistema.

- **Aplicación**  
  Implementa los casos de uso y la orquestación de las reglas de negocio.

- **Infraestructura**  
  Implementa el acceso a datos y las configuraciones técnicas.

- **Presentación (Web)**  
  Contiene los controladores, vistas, modelos de vista y la interfaz de usuario.

Esta separación permite un bajo acoplamiento entre capas y facilita el mantenimiento del sistema.

---

## Tecnologías utilizadas

- .NET (ASP.NET Core MVC)
- C#
- Entity Framework Core
- SQL Server
- Razor Views
- Inyección de dependencias integrada en .NET
- Patrón repositorio
- Patrón de servicios de aplicación
- HTML, CSS y Bootstrap

---

## Modelo funcional

### Contenedores

Un contenedor representa una instancia del proceso logístico y contiene la información necesaria para controlar su recorrido dentro del flujo.

Cada contenedor mantiene el paso actual del proceso y su estado general de ejecución.

---

### Flujo de trabajo

El proceso operativo se define como una secuencia ordenada de pasos.

Un contenedor únicamente puede avanzar al siguiente paso inmediato del flujo, garantizando el orden y la coherencia del proceso.

---

### Subprocesos

Cada paso del flujo permite registrar uno o varios subprocesos, que representan validaciones, confirmaciones u operaciones asociadas a la etapa actual.

Los subprocesos no bloquean el avance del flujo principal y se registran con fines de control y trazabilidad.

---

## Control del flujo

El sistema garantiza que:

- los pasos se ejecutan en orden,
- no es posible saltar ni revertir etapas,
- los flujos finalizados no pueden modificarse.

Las validaciones del proceso se implementan en la capa de aplicación, manteniendo la interfaz libre de lógica de negocio.

---

## Interfaz de usuario

La aplicación ofrece:

- una vista de listado de contenedores,
- un formulario de creación de contenedores,
- una vista de detalle que permite:
  - visualizar el paso actual,
  - consultar el estado general,
  - ver el progreso del flujo,
  - registrar subprocesos del paso en curso,
  - avanzar el proceso.

El indicador de progreso se calcula dinámicamente a partir del paso actual del flujo.

---

## Principios de diseño

- Separación clara entre lógica de negocio y presentación.
- Acceso a datos desacoplado mediante contratos de repositorio.
- Uso de modelos de vista para la capa de presentación.
- Definición centralizada de subprocesos para evitar duplicación de lógica.
- Estructura preparada para evolución funcional.

---

## Requisitos previos

- .NET SDK
- SQL Server o SQL Server Express
- Visual Studio o un IDE compatible con .NET

---

## Puesta en marcha

1. Clonar el repositorio.
2. Configurar la cadena de conexión a la base de datos en el proyecto web.
se encuentra la cadena en el archivo JSON.
3. Restaurar las dependencias del proyecto.
dotnet restore

4. Ejecutar las migraciones de base de datos.
en consola:
Add-Migration InitialCreate
Update-Database

5. Ejecutar la aplicación web.

---

## Base de datos

La base de datos se genera mediante migraciones de Entity Framework Core e incluye:

- una tabla principal para los contenedores,
- una tabla relacionada para los subprocesos registrados.

El esquema permite manejar subprocesos flexibles y soportar la evolución del flujo.

---

## Escalabilidad y evolución

La arquitectura permite incorporar de forma sencilla:

- gestión de documentos y adjuntos,
- definición de subprocesos desde base de datos,
- integración con sistemas externos,
- control de usuarios y permisos,
- auditoría y reportes.

---

ESTIVEN PARRA DESARROLLADOR DE SOFTWARE 2026