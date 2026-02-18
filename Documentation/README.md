# Knowzy

> Generado automáticamente el 2026-02-13 18:11

## Arquitectura

**Xipe Boilerplate** (`xipe-boilerplate`)

## Estructura de la Solución

```
Knowzy/
├── Knowzy.sln
├── Knowzy.Domain/
│   ├── Entities/
│   ├── Interfaces/
│   ├── DTOs/
├── Knowzy.Api/
│   ├── Data/
│   ├── Services/
│   ├── Controllers/
│   ├── Properties/
├── Knowzy.Web/
│   ├── Services/
│   ├── Components/Pages/Auth/
│   ├── Components/Pages/Admin/
│   ├── Components/Layout/
│   ├── Properties/
│   ├── wwwroot/
│   ├── wwwroot/css/
└── documentation/
    └── README.md
```

## Proyectos

| Proyecto | Tipo | Descripción |
|----------|------|-------------|
| `Knowzy.Domain` | classlib | Entidades, DTOs y lógica de dominio |
| `Knowzy.Api` | webapi | API REST con Controllers y Services |
| `Knowzy.Web` | blazor | Proyecto Web |

## Configuración Inicial

### Puertos
- **HTTPS:** 9101
- **HTTP:** 8101

### Base de Datos
SQLite configurado en `Knowzy.Api/appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=knowzy.db"
  }
}
```

## Comandos Útiles

### Compilar
```bash
cd Knowzy
dotnet build
```

### Ejecutar API
```bash
cd Knowzy.Api
dotnet run
```

### Ejecutar Migraciones
```bash
cd Knowzy.Api
dotnet ef migrations add Initial
dotnet ef database update
```

## Flujo de Desarrollo con Diana

### 1. Crear Entidad
Crear archivo en `Knowzy.Domain/Entities/`:

```csharp
using Knowzy.Domain.Core;

namespace Knowzy.Domain.Entities;

public class Product : BaseEntity
{
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public string? Description { get; set; }
}
```

### 2. Ejecutar Diana
Diana genera automáticamente:
- ✅ `ProductOutputDto.cs` - DTO de salida
- ✅ `ProductInputDto.cs` - DTO de entrada
- ✅ `ProductExtensions.cs` - Mapeos Entity ↔ DTO
- ✅ `IProductService.cs` - Interface del servicio
- ✅ `ProductService.cs` - Servicio CRUD (en Services/Services/)
- ✅ `ProductServiceDecorator.cs` - Decorador para lógica custom
- ✅ `ProductController.cs` - Endpoints REST
- ✅ Actualiza `AppDbContext.cs` con DbSet
- ✅ Actualiza `Program.cs` con registro de servicios

### 3. Agregar Lógica de Negocio
Editar el **Decorator** (NO el servicio generado):

```csharp
// Knowzy.Api/Services/Decorators/ProductServiceDecorator.cs
public async Task<ProductOutputDto> CreateAsync(ProductInputDto input)
{
    // Validación custom
    if (input.Price < 0)
        throw new ValidationException("Price cannot be negative");
    
    var result = await _inner.CreateAsync(input);
    
    // Post-procesamiento
    _logger.LogInformation("Product created: {Id}", result.Id);
    
    return result;
}
```

## Estructura de Carpetas por Proyecto

### Knowzy.Domain
| Carpeta | Contenido |
|---------|-----------|
| `/Core` | BaseEntity y clases base |
| `/Entities` | Entidades del negocio |
| `/DTOs` | Data Transfer Objects (generados) |
| `/Extensions` | Métodos de extensión para mapeo |

### Knowzy.Api
| Carpeta | Contenido |
|---------|-----------|
| `/Controllers` | Endpoints REST |
| `/Data` | DbContext |
| `/Services/Interfaces` | Contratos de servicios |
| `/Services/Services` | Servicios CRUD (NO EDITAR) |
| `/Services/Decorators` | Lógica custom (SEGURO EDITAR) |

### Knowzy.Web

## Notas

- Framework: `net9.0`
- Generado por: **LlmPipeline + Diana**
