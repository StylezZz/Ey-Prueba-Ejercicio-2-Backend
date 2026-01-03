# BackendEjercicio2

API REST para la gestión de proveedores y evaluación de riesgos.

## Tecnologías

- .NET 10
- Entity Framework Core
- SQL Server

## Estructura del Proyecto

```
BackendEjercicio2/
├── Controllers/
│   ├── ProvidersController.cs    # CRUD de proveedores
│   └── RiskController.cs          # Evaluación de riesgos
├── Models/
│   └── Entities/
│       └── Provider.cs            # Modelo de proveedor
├── Services/
│   ├── IRiskService.cs           
│   └── RiskService.cs             # Servicio de evaluación de riesgos
├── Data/
│   └── db.cs                      # Contexto de EF
└── Program.cs                     # Configuración de la app
```

## Configuración

### 1. Base de Datos

Editar `appsettings.json` con la cadena de conexión a SQL Server:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=;Database=;Trusted_Connection=;TrustServerCertificate=;"
}
```

### 2. API de Python (opcional)

Si usas el servicio de riesgos con Python:

```json
"PythonApi": {
  "BaseUrl": "http://localhost:8000",
  "ApiKey": ""
}
```

La API estará disponible en: `https://localhost:7xxx` o `http://localhost:5xxx`


## Endpoints

### Providers

- `GET /api/providers` - Listar todos los proveedores
- `GET /api/providers/{id}` - Obtener un proveedor por ID
- `POST /api/providers` - Crear un nuevo proveedor
- `PUT /api/providers/{id}` - Actualizar un proveedor
- `DELETE /api/providers/{id}` - Eliminar un proveedor

### Risk

- `POST /api/risk/{providerId}/all` - Evaluar riesgo con todas las fuentes
- `POST /api/risk/{providerId}/source/{sourceName}` - Evaluar riesgo con una fuente específica

## Modelo Provider

```json
{
  "legalName": "string",
  "tradeName": "string",
  "taxId": "string (11 caracteres)",
  "phone": "string",
  "email": "string",
  "website": "string",
  "addresss": "string",
  "country": "string",
  "annualRevenue": 0
}
```

## CORS

Configurado para aceptar peticiones desde: `http://localhost:5173` -- Frontend en localhost, con su respectivo puerto.

## Créditos
Desarrollado por Christian Carrillo.