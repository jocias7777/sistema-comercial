# Sistema Comercial

> ⚠️ **Estado**: En desarrollo

Sistema de gestión comercial desarrollado con Angular y .NET. Admite gestión de productos, inventario, clientes, proveedores, compras y más.

## Stack Tecnológico

- **Frontend**: Angular 21 + Tailwind CSS
- **Backend**: .NET 9 + ASP.NET Core
- **Base de datos**: SQL Server
- **Arquitectura**: Clean Architecture (CQRS)

## Estructura del Proyecto

```
├── src/
│   ├── SistemaComercial.API/        # API REST
│   ├── SistemaComercial.Application/ # Lógica de negocio (CQRS)
│   ├── SistemaComercial.Domain/     # Entidades y dominios
│   ├── SistemaComercial.Infrastructure/ # Persistencia
│   └── SistemaComercial.Shared/     # Componentes compartidos
├── sistema-comercial-frontend/      # Aplicación Angular
└── tests/                           # Pruebas unitarias
```

## Requisitos

- .NET 9 SDK
- Node.js 18+
- Angular CLI 21
- SQL Server

## Configuración

### Backend

```bash
cd src/SistemaComercial.API
dotnet restore
dotnet run
```

### Frontend

```bash
cd sistema-comercial-frontend
npm install
ng serve
```

## Módulos

- [x] Autenticación y usuarios
- [ ] Productos e inventario
- [ ] Clientes
- [ ] Proveedores
- [ ] Compras
- [ ] Configuración (bodegas, sucursales, listas de precios)

---

Desarrollado con ❤️