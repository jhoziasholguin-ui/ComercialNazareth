# Flujos de bodega Comercial Nazareth Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Convertir el proyecto en una gestión propia de bodega, centrada en caja, inventario, vencimientos y reposición, sin complicar el código ni retirar la API.

**Architecture:** Mantener ASP.NET Core MVC y ADO.NET. Añadir un repositorio de bodega pequeño para lecturas operativas y otro de compras para registrar una reposición y aumentar stock dentro de una transacción SQL. Conservar los CRUD existentes y presentar formularios, detalles y confirmaciones con componentes visuales nuevos.

**Tech Stack:** ASP.NET Core MVC .NET 10, SQL Server, ADO.NET, Razor, Bootstrap Icons y CSS propio.

## Global Constraints

- La base de datos se llama exactamente `BD_Nazareth`.
- La solución conserva `ComercialNazareth.slnx`, `ComercialNazareth.sln` y `ComercialNazareth.slnLaunch`.
- La API `ComercialNazareth.API` permanece en la solución.
- Las imágenes de productos admiten como máximo 90 KB.
- El código debe ser directo y fácil de explicar.

---

### Task 1: Identidad técnica

**Files:** código C#, Razor y archivo HTTP del proyecto.

**Interfaces:**
- Consumes: solución existente.
- Produces: namespaces `ComercialNazareth` y `ComercialNazareth.API` sin referencias a `ProyectoMVC`.

- [ ] Crear una prueba de contrato que busque nombres heredados.
- [ ] Ejecutarla y comprobar que falla por referencias a `ProyectoMVC`.
- [ ] Renombrar namespaces y archivo HTTP.
- [ ] Ejecutar la prueba y comprobar que pasa.

### Task 2: Datos de inventario y reposición

**Files:** `BD_Nazareth.sql`, `BD_Nazareth_Actualizacion_Bodega.sql`, modelos y repositorios de bodega.

**Interfaces:**
- Consumes: `Producto`, conexión `CadenaSQL`.
- Produces: fecha de vencimiento, proveedor, compra y actualización automática de stock.

- [ ] Crear contratos para las tablas, columnas y transacción de compra.
- [ ] Comprobar el fallo inicial.
- [ ] Añadir SQL idempotente y clases ADO.NET mínimas.
- [ ] Comprobar que los contratos pasan.

### Task 3: Flujos de caja, inventario y reposición

**Files:** controladores, view models, layout y vistas de `Home`, `Inventario`, `Compras` y `Proveedores`.

**Interfaces:**
- Consumes: `IBodegaRepository`, `ICompraRepository`.
- Produces: resumen diario, alertas de stock, próximos vencimientos y registro de compras.

- [ ] Crear contratos de rutas, navegación y validación.
- [ ] Comprobar el fallo inicial.
- [ ] Implementar controladores y vistas simples.
- [ ] Comprobar que los contratos pasan.

### Task 4: Sistema visual propio

**Files:** `wwwroot/css/site.css` y vistas CRUD.

**Interfaces:**
- Consumes: formularios y acciones MVC existentes.
- Produces: encabezados operativos, hojas de formulario, fichas de detalle, confirmaciones y listados sin componentes visuales heredados.

- [ ] Crear contratos para las nuevas clases visuales y ausencia de estilos ReparaTech.
- [ ] Comprobar el fallo inicial.
- [ ] Reemplazar estilos antiguos y aplicar los nuevos componentes.
- [ ] Ejecutar todas las verificaciones estáticas.

### Task 5: Empaquetado y revisión

**Files:** solución completa y ZIP final.

**Interfaces:**
- Consumes: proyecto verificado.
- Produces: ZIP íntegro, abrible desde `.slnx` y con ambos proyectos configurados para iniciar.

- [ ] Revisar seguridad, coherencia SQL/C# y rutas.
- [ ] Ejecutar pruebas disponibles y registrar la limitación si no existe SDK .NET.
- [ ] Crear ZIP y validar su contenido.

