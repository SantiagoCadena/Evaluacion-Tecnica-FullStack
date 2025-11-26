# Sistema de Gestión de Inventarios (Microservicios)

Este proyecto implementa una solución Full Stack para la gestión de productos y transacciones utilizando una arquitectura de microservicios síncronos.

## Tecnologías
- **Backend:** .NET 10 (Web API)
- **Frontend:** React + Vite
- **Base de Datos:** SQL Server (LocalDB)
- **Comunicación:** HTTP Client (Síncrona)

## Requisitos Previos
- .NET 10 SDK instalado.
- Node.js (LTS) instalado.
- Visual Studio 2022 o VS Code.

## Instrucciones de Ejecución

### 1. Base de Datos 
Ejecutar el script `ScriptBaseDatos.sql` ubicado en la raíz de este proyecto en su servidor SQL Server local.

### 2. Backend
1. Abrir la solución `SolucionInventario.sln` en Visual Studio.
2. Configurar `ApiProductos` y `ApiTransacciones` como proyectos de inicio múltiple.
3. Verificar las cadenas de conexión en `appsettings.json` de ambos proyectos.
4. Ejecutar la solución (F5).
   - ApiProductos correrá en: http://localhost:5042
   - ApiTransacciones correrá en: http://localhost:5266

### 3. Frontend
1. Abrir una terminal en la carpeta `frontend-inventario`.
2. Ejecutar `npm install` para restaurar paquetes.
3. Ejecutar `npm run dev` para iniciar el servidor de desarrollo.
4. Abrir el navegador en la URL indicada (ej: http://localhost:5173).

## Evidencias
El sistema permite:
- Listado dinámico de productos.
- Registro de transacciones con validación de stock en tiempo real.
- Visualización de historial de transacciones.
