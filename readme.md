# Sistema de Gestión de Biblioteca - TheLibraryNacional

## Descripción
Sistema de gestión bibliotecaria desarrollado con **arquitectura limpia (Clean Architecture)** que implementa patrones de diseño modernos.

---

## Características Técnicas

### Backend
- **Framework:** .NET 8  
- **Arquitectura:** Clean Architecture  
- **Patrón:** MVC tradicional  

**Acceso a Datos:**
- Entity Framework Core  
- Patrón Repository + Unit of Work  
- Fluent API para configuración  
- Validación: Fluent Validation  
- Base de Datos: SQL Server con migraciones automáticas  

### Frontend
- **UI Framework:** Bootstrap 5  
- **JavaScript:** jQuery 3.6

**Componentes:**
- DataTables para tablas interactivas  
- jQuery Confirm para diálogos modales  
- Estilos: CSS3 con diseño responsive  

---

## Estructura del Proyecto

### Capas de la Aplicación
- **TheLibraryNacional** - Capa de Presentación
  - Controllers (MVC)
  - Views (Razor)
  - Models
  - Assets estáticos (CSS, JS, imágenes)

- **TheLibraryNacional.Service** - Capa de Servicios
  - Servicios de aplicación
  - ViewModels
  - Interfaces de servicios
  - Validadores (Fluent Validation)
  - Implementaciones de servicios de negocio

- **TheLibraryNacional.Domain** - Capa de Dominio
  - Entidades del dominio
  - Enumeraciones
  - Value Objects
  - Interfaces de repositorio

- **TheLibraryNacional.Persistence** - Capa de Infraestructura
  - ApplicationDbContext
  - Migraciones de base de datos
  - Implementaciones de repositorios
  - Configuraciones de entidades (Fluent API)
  - Implementación de Unit of Work


---

## Configuración y Ejecución

### Prerrequisitos
- .NET 8 SDK  
- SQL Server 2019 o superior  
- IDE (Visual Studio 2022, VS Code o similar)  

### Pasos de Instalación
1. Clonar el repositorio  
2. Configurar la cadena de conexión en `appsettings.json`  
3. Restaurar los paquetes NuGet  
4. Ejecutar la aplicación (las migraciones se aplican automáticamente)  

### Configuración de Base de Datos
- Crear automáticamente la base de datos si no existe  
- Aplicar migraciones pendientes al iniciar  
- Usar SQL Server como proveedor de base de datos  

---

## Patrones Implementados

### Clean Architecture
- Separación clara entre:
  - Dominio (entidades y reglas de negocio)  
  - Service (casos de uso)  
  - Persistence (acceso a datos, servicios externos)  
  - Presentación (interfaz de usuario)  

### Repository Pattern
- Abstracción del acceso a datos mediante repositorios genéricos y específicos  

### Unit of Work
- Manejo transaccional de operaciones de base de datos  

### Dependency Injection
- Inyección de dependencias nativa de .NET Core  

### Validaciones
- Validaciones del lado del servidor con Fluent Validation  
- Validaciones del lado del cliente con jQuery  
- Validaciones a nivel de base de datos con restricciones  

---

## Frontend

### Tecnologías Utilizadas
- **Bootstrap 5** para diseño responsive  
- **jQuery** para manipulación DOM y AJAX  

**Componentes:**
- **DataTables**
  - Paginación  
  - Búsqueda  
  - Ordenamiento  
  - Filtrado  
- **jQuery Confirm**
  - Diálogos de confirmación  
  - Alertas estilizadas  
  - Modal windows  

### Características UI/UX
- Interfaz responsive  
- Tablas interactivas con AJAX  
- Formularios con validación 

---

## Migraciones
- Sistema de migraciones de **Entity Framework Core**  
- Ejecución automática al iniciar la aplicación  
- Versionado de esquema de base de datos  
- Soporte para rollback de cambios  

---

## Configuración del Entorno

### Desarrollo
1. Clonar repositorio  
2. Configurar conexión a SQL Server LocalDB o instancia local  
3. Ejecutar aplicación  

---