# PropertyAPI - .NET 9 + MongoDB

API Web para gestión de propiedades inmobiliarias con MongoDB.

## 🚀 Características

- Listado paginado de propiedades
- Endpoint de detalles de propiedad
- Filtros por nombre, dirección y rango de precio
- Ordenamiento por precio e ID
- Respuestas JSON con metadata de paginación
- .NET 9 + MongoDB

## 📋 Prerrequisitos

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [MongoDB Community Server](https://www.mongodb.com/try/download/community)
- [MongoDB Shell (mongosh)](https://www.mongodb.com/try/download/shell)

## 🛠️ Instalación Rápida

### Opción 1: Ejecución Automática (Windows)
1. Ejecutar `run-demo.bat`
2. Esperar a que configure MongoDB
3. La API se iniciará automáticamente

### Opción 2: Configuración Manual

#### 1. Configurar MongoDB
```bash
cd MongoDB-Scripts

# Linux/Mac
chmod +x setup-and-seed.sh
./setup-and-seed.sh

# Windows
setup-and-seed.bat