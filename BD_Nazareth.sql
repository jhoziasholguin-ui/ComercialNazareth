USE master;
GO
IF DB_ID('BD_Nazareth') IS NOT NULL
BEGIN
    ALTER DATABASE BD_Nazareth SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE BD_Nazareth;
END
GO
CREATE DATABASE BD_Nazareth;
GO
USE BD_Nazareth;
GO
CREATE TABLE Categoria
(
    IdCategoria INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL,
    Estado BIT NOT NULL
        CONSTRAINT DF_Categoria_Estado DEFAULT 1,
    FechaCreacion DATETIME2 NOT NULL
        CONSTRAINT DF_Categoria_FechaCreacion DEFAULT GETDATE(),
    FechaActualizacion DATETIME2 NULL
);
GO
CREATE TABLE Marca
(
    IdMarca INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL,
    Estado BIT NOT NULL
        CONSTRAINT DF_Marca_Estado DEFAULT 1,
    FechaCreacion DATETIME2 NOT NULL
        CONSTRAINT DF_Marca_FechaCreacion DEFAULT GETDATE(),
    FechaActualizacion DATETIME2 NULL
);
GO
CREATE TABLE Producto
(
    IdProducto INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(150) NOT NULL,
    Descripcion VARCHAR(300) NULL,
    Precio DECIMAL(10,2) NOT NULL,
    Stock INT NOT NULL,
    Estado BIT NOT NULL
        CONSTRAINT DF_Producto_Estado DEFAULT 1,
    IdCategoria INT NOT NULL,
    IdMarca INT NOT NULL,
    Imagen VARCHAR(250) NULL,
    StockMinimo INT NOT NULL
        CONSTRAINT DF_Producto_StockMinimo DEFAULT 5,
    FechaVencimiento DATE NULL,
    FechaCreacion DATETIME2 NOT NULL
        CONSTRAINT DF_Producto_FechaCreacion DEFAULT GETDATE(),
    FechaActualizacion DATETIME2 NULL,
    CONSTRAINT FK_Producto_Categoria
        FOREIGN KEY (IdCategoria)
        REFERENCES Categoria(IdCategoria),
    CONSTRAINT FK_Producto_Marca
        FOREIGN KEY (IdMarca)
        REFERENCES Marca(IdMarca),
    CONSTRAINT CK_Producto_Precio
        CHECK (Precio >= 0),
    CONSTRAINT CK_Producto_Stock
        CHECK (Stock >= 0),
    CONSTRAINT CK_Producto_StockMinimo
        CHECK (StockMinimo >= 0)
);
GO
CREATE TABLE Proveedor
(
    IdProveedor INT IDENTITY(1,1) PRIMARY KEY,
    RazonSocial VARCHAR(150) NOT NULL,
    Ruc VARCHAR(11) NULL,
    Telefono VARCHAR(20) NULL,
    Estado BIT NOT NULL CONSTRAINT DF_Proveedor_Estado DEFAULT 1
);
GO
CREATE TABLE Compra
(
    IdCompra INT IDENTITY(1,1) PRIMARY KEY,
    IdProveedor INT NOT NULL,
    IdProducto INT NOT NULL,
    Cantidad INT NOT NULL,
    CostoUnitario DECIMAL(10,2) NOT NULL,
    Total DECIMAL(10,2) NOT NULL,
    FechaCompra DATE NOT NULL,
    Observacion VARCHAR(250) NULL,
    FechaRegistro DATETIME2 NOT NULL CONSTRAINT DF_Compra_FechaRegistro DEFAULT GETDATE(),
    CONSTRAINT FK_Compra_Proveedor FOREIGN KEY (IdProveedor) REFERENCES Proveedor(IdProveedor),
    CONSTRAINT FK_Compra_Producto FOREIGN KEY (IdProducto) REFERENCES Producto(IdProducto),
    CONSTRAINT CK_Compra_Cantidad CHECK (Cantidad > 0),
    CONSTRAINT CK_Compra_Costo CHECK (CostoUnitario > 0)
);
GO
CREATE TABLE Cliente
(
    IdCliente INT IDENTITY(1,1) PRIMARY KEY,
    TipoDocumento VARCHAR(10) NOT NULL,
    NumeroDocumento VARCHAR(20) NOT NULL,
    Nombres VARCHAR(100) NOT NULL,
    Apellidos VARCHAR(100) NOT NULL,
    Telefono VARCHAR(20) NULL,
    Email VARCHAR(150) NULL,
    Direccion VARCHAR(250) NULL,
    Estado BIT NOT NULL
        CONSTRAINT DF_Cliente_Estado DEFAULT 1,
    FechaCreacion DATETIME2 NOT NULL
        CONSTRAINT DF_Cliente_FechaCreacion DEFAULT GETDATE(),
    FechaActualizacion DATETIME2 NULL,
    CONSTRAINT UQ_Cliente_NumeroDocumento
        UNIQUE (NumeroDocumento)
);
GO
CREATE TABLE Rol
(
    IdRol INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(50) NOT NULL,
    Estado BIT NOT NULL
        CONSTRAINT DF_Rol_Estado DEFAULT 1,
    CONSTRAINT UQ_Rol_Nombre
        UNIQUE (Nombre)
);
GO
CREATE TABLE Usuario
(
    IdUsuario INT IDENTITY(1,1) PRIMARY KEY,
    Nombres VARCHAR(100) NOT NULL,
    Apellidos VARCHAR(100) NOT NULL,
    Email VARCHAR(150) NOT NULL,
    PasswordHash NVARCHAR(500) NOT NULL,
    IdRol INT NOT NULL,
    Estado BIT NOT NULL
        CONSTRAINT DF_Usuario_Estado DEFAULT 1,
    FechaCreacion DATETIME2 NOT NULL
        CONSTRAINT DF_Usuario_FechaCreacion DEFAULT GETDATE(),
    FechaActualizacion DATETIME2 NULL,
    CONSTRAINT UQ_Usuario_Email
        UNIQUE (Email),
    CONSTRAINT FK_Usuario_Rol
        FOREIGN KEY (IdRol)
        REFERENCES Rol(IdRol)
);
GO
CREATE TABLE Venta
(
    IdVenta INT IDENTITY(1,1) PRIMARY KEY,
    IdCliente INT NULL,
    IdUsuario INT NOT NULL,
    FechaVenta DATETIME2 NOT NULL
        CONSTRAINT DF_Venta_FechaVenta DEFAULT GETDATE(),
    MetodoPago VARCHAR(30) NOT NULL,
    Total DECIMAL(10,2) NOT NULL,
    Estado VARCHAR(20) NOT NULL
        CONSTRAINT DF_Venta_Estado DEFAULT 'REGISTRADA',
    CONSTRAINT FK_Venta_Cliente
        FOREIGN KEY (IdCliente)
        REFERENCES Cliente(IdCliente),
    CONSTRAINT FK_Venta_Usuario
        FOREIGN KEY (IdUsuario)
        REFERENCES Usuario(IdUsuario),
    CONSTRAINT CK_Venta_Total
        CHECK (Total >= 0)
);
GO
CREATE TABLE DetalleVenta
(
    IdDetalleVenta INT IDENTITY(1,1) PRIMARY KEY,
    IdVenta INT NOT NULL,
    IdProducto INT NOT NULL,
    Cantidad INT NOT NULL,
    PrecioUnitario DECIMAL(10,2) NOT NULL,
    Subtotal DECIMAL(10,2) NOT NULL,
    CONSTRAINT FK_DetalleVenta_Venta
        FOREIGN KEY (IdVenta)
        REFERENCES Venta(IdVenta),
    CONSTRAINT FK_DetalleVenta_Producto
        FOREIGN KEY (IdProducto)
        REFERENCES Producto(IdProducto),
    CONSTRAINT CK_DetalleVenta_Cantidad
        CHECK (Cantidad > 0),
    CONSTRAINT CK_DetalleVenta_Precio
        CHECK (PrecioUnitario >= 0),
    CONSTRAINT CK_DetalleVenta_Subtotal
        CHECK (Subtotal >= 0)
);
GO
CREATE OR ALTER PROCEDURE usp_Producto_Registrar
    @Nombre VARCHAR(150),
    @Descripcion VARCHAR(300) = NULL,
    @Precio DECIMAL(10,2),
    @Stock INT,
    @StockMinimo INT,
    @FechaVencimiento DATE = NULL,
    @Estado BIT,
    @IdCategoria INT,
    @IdMarca INT,
    @Imagen VARCHAR(250) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Producto
    (
        Nombre,
        Descripcion,
        Precio,
        Stock,
        StockMinimo,
        FechaVencimiento,
        Estado,
        IdCategoria,
        IdMarca,
        Imagen,
        FechaCreacion
    )
    VALUES
    (
        @Nombre,
        @Descripcion,
        @Precio,
        @Stock,
        @StockMinimo,
        @FechaVencimiento,
        @Estado,
        @IdCategoria,
        @IdMarca,
        @Imagen,
        GETDATE()
    );
END;
GO
CREATE OR ALTER PROCEDURE usp_Producto_ObtenerPorId
    @IdProducto INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        p.IdProducto,
        p.Nombre,
        p.Descripcion,
        p.Precio,
        p.Stock,
        p.StockMinimo,
        p.FechaVencimiento,
        p.Estado,
        p.IdCategoria,
        p.IdMarca,
        p.Imagen,
        p.FechaCreacion,
        p.FechaActualizacion,
        c.Nombre AS Categoria,
        m.Nombre AS Marca
    FROM Producto p
    INNER JOIN Categoria c
        ON p.IdCategoria = c.IdCategoria
    INNER JOIN Marca m
        ON p.IdMarca = m.IdMarca
    WHERE p.IdProducto = @IdProducto;
END;
GO
CREATE OR ALTER PROCEDURE usp_Producto_Actualizar
    @IdProducto INT,
    @Nombre VARCHAR(150),
    @Descripcion VARCHAR(300) = NULL,
    @Precio DECIMAL(10,2),
    @Stock INT,
    @StockMinimo INT,
    @FechaVencimiento DATE = NULL,
    @Estado BIT,
    @IdCategoria INT,
    @IdMarca INT,
    @Imagen VARCHAR(250) = NULL
AS
BEGIN
    SET NOCOUNT OFF;

    UPDATE Producto
    SET
        Nombre = @Nombre,
        Descripcion = @Descripcion,
        Precio = @Precio,
        Stock = @Stock,
        StockMinimo = @StockMinimo,
        FechaVencimiento = @FechaVencimiento,
        Estado = @Estado,
        IdCategoria = @IdCategoria,
        IdMarca = @IdMarca,
        Imagen = @Imagen,
        FechaActualizacion = GETDATE()
    WHERE IdProducto = @IdProducto;
END;
GO
CREATE OR ALTER PROCEDURE usp_Producto_EliminarLogico
    @IdProducto INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Producto
    SET
        Estado = 0,
        FechaActualizacion = GETDATE()
    WHERE IdProducto = @IdProducto
      AND Estado = 1;
END;
GO
CREATE OR ALTER PROCEDURE usp_Producto_Reactivar
    @IdProducto INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Producto
    SET
        Estado = 1,
        FechaActualizacion = GETDATE()
    WHERE IdProducto = @IdProducto
      AND Estado = 0;
END;
GO
CREATE OR ALTER PROCEDURE usp_Producto_Listar
    @Busqueda VARCHAR(150) = NULL,
    @Estado BIT = NULL,
    @Pagina INT = 1,
    @CantidadPorPagina INT = 5
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        p.IdProducto,
        p.Imagen,
        p.Nombre,
        c.Nombre AS Categoria,
        m.Nombre AS Marca,
        p.Precio,
        p.Stock,
        p.StockMinimo,
        p.FechaVencimiento,
        p.Estado
    FROM Producto p
    INNER JOIN Categoria c
        ON p.IdCategoria = c.IdCategoria
    INNER JOIN Marca m
        ON p.IdMarca = m.IdMarca
    WHERE
        (
            @Busqueda IS NULL
            OR @Busqueda = ''
            OR p.Nombre LIKE '%' + @Busqueda + '%'
            OR c.Nombre LIKE '%' + @Busqueda + '%'
            OR m.Nombre LIKE '%' + @Busqueda + '%'
        )
        AND
        (
            @Estado IS NULL
            OR p.Estado = @Estado
        )
    ORDER BY p.IdProducto DESC
    OFFSET (@Pagina - 1) * @CantidadPorPagina ROWS
    FETCH NEXT @CantidadPorPagina ROWS ONLY;
END;
GO
CREATE OR ALTER PROCEDURE usp_Producto_Contar
    @Busqueda VARCHAR(150) = NULL,
    @Estado BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*) AS Total
    FROM Producto p
    INNER JOIN Categoria c
        ON p.IdCategoria = c.IdCategoria
    INNER JOIN Marca m
        ON p.IdMarca = m.IdMarca
    WHERE
        (
            @Busqueda IS NULL
            OR @Busqueda = ''
            OR p.Nombre LIKE '%' + @Busqueda + '%'
            OR c.Nombre LIKE '%' + @Busqueda + '%'
            OR m.Nombre LIKE '%' + @Busqueda + '%'
        )
        AND
        (
            @Estado IS NULL
            OR p.Estado = @Estado
        );
END;
GO
CREATE OR ALTER PROCEDURE usp_Categoria_Listar
    @Busqueda VARCHAR(100) = NULL,
    @Estado BIT = NULL,
    @Pagina INT = 1,
    @CantidadPorPagina INT = 5
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        IdCategoria,
        Nombre,
        Estado,
        FechaCreacion,
        FechaActualizacion
    FROM Categoria
    WHERE
        (
            @Busqueda IS NULL
            OR @Busqueda = ''
            OR Nombre LIKE '%' + @Busqueda + '%'
        )
        AND
        (
            @Estado IS NULL
            OR Estado = @Estado
        )
    ORDER BY IdCategoria DESC
    OFFSET (@Pagina - 1) * @CantidadPorPagina ROWS
    FETCH NEXT @CantidadPorPagina ROWS ONLY;
END;
GO
CREATE OR ALTER PROCEDURE usp_Categoria_Contar
    @Busqueda VARCHAR(100) = NULL,
    @Estado BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*) AS Total
    FROM Categoria
    WHERE
        (
            @Busqueda IS NULL
            OR @Busqueda = ''
            OR Nombre LIKE '%' + @Busqueda + '%'
        )
        AND
        (
            @Estado IS NULL
            OR Estado = @Estado
        );
END;
GO
CREATE OR ALTER PROCEDURE usp_Categoria_Registrar
    @Nombre VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Categoria
    (
        Nombre,
        Estado,
        FechaCreacion
    )
    VALUES
    (
        @Nombre,
        1,
        GETDATE()
    );
END;
GO
CREATE OR ALTER PROCEDURE usp_Categoria_ObtenerPorId
    @IdCategoria INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        IdCategoria,
        Nombre,
        Estado,
        FechaCreacion,
        FechaActualizacion
    FROM Categoria
    WHERE IdCategoria = @IdCategoria;
END;
GO
CREATE OR ALTER PROCEDURE usp_Categoria_Actualizar
    @IdCategoria INT,
    @Nombre VARCHAR(100),
    @Estado BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Categoria
    SET
        Nombre = @Nombre,
        Estado = @Estado,
        FechaActualizacion = GETDATE()
    WHERE IdCategoria = @IdCategoria;
END;
GO
CREATE OR ALTER PROCEDURE usp_Categoria_EliminarLogico
    @IdCategoria INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Categoria
    SET
        Estado = 0,
        FechaActualizacion = GETDATE()
    WHERE IdCategoria = @IdCategoria
      AND Estado = 1;
END;
GO
CREATE OR ALTER PROCEDURE usp_Categoria_Reactivar
    @IdCategoria INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Categoria
    SET
        Estado = 1,
        FechaActualizacion = GETDATE()
    WHERE IdCategoria = @IdCategoria
      AND Estado = 0;
END;
GO
CREATE OR ALTER PROCEDURE usp_Marca_Listar
    @Busqueda VARCHAR(100) = NULL,
    @Estado BIT = NULL,
    @Pagina INT = 1,
    @CantidadPorPagina INT = 5
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        IdMarca,
        Nombre,
        Estado,
        FechaCreacion,
        FechaActualizacion
    FROM Marca
    WHERE
        (
            @Busqueda IS NULL
            OR @Busqueda = ''
            OR Nombre LIKE '%' + @Busqueda + '%'
        )
        AND
        (
            @Estado IS NULL
            OR Estado = @Estado
        )
    ORDER BY IdMarca DESC
    OFFSET (@Pagina - 1) * @CantidadPorPagina ROWS
    FETCH NEXT @CantidadPorPagina ROWS ONLY;
END;
GO
CREATE OR ALTER PROCEDURE usp_Marca_Contar
    @Busqueda VARCHAR(100) = NULL,
    @Estado BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*) AS Total
    FROM Marca
    WHERE
        (
            @Busqueda IS NULL
            OR @Busqueda = ''
            OR Nombre LIKE '%' + @Busqueda + '%'
        )
        AND
        (
            @Estado IS NULL
            OR Estado = @Estado
        );
END;
GO
CREATE OR ALTER PROCEDURE usp_Marca_ObtenerPorId
    @IdMarca INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        IdMarca,
        Nombre,
        Estado,
        FechaCreacion,
        FechaActualizacion
    FROM Marca
    WHERE IdMarca = @IdMarca;
END;
GO
CREATE OR ALTER PROCEDURE usp_Marca_Registrar
    @Nombre VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Marca
    (
        Nombre,
        Estado,
        FechaCreacion
    )
    VALUES
    (
        @Nombre,
        1,
        GETDATE()
    );
END;
GO
CREATE OR ALTER PROCEDURE usp_Marca_Actualizar
    @IdMarca INT,
    @Nombre VARCHAR(100),
    @Estado BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Marca
    SET
        Nombre = @Nombre,
        Estado = @Estado,
        FechaActualizacion = GETDATE()
    WHERE IdMarca = @IdMarca;
END;
GO
CREATE OR ALTER PROCEDURE usp_Marca_EliminarLogico
    @IdMarca INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Marca
    SET
        Estado = 0,
        FechaActualizacion = GETDATE()
    WHERE IdMarca = @IdMarca
      AND Estado = 1;
END;
GO
CREATE OR ALTER PROCEDURE usp_Marca_Reactivar
    @IdMarca INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Marca
    SET
        Estado = 1,
        FechaActualizacion = GETDATE()
    WHERE IdMarca = @IdMarca
      AND Estado = 0;
END;
GO
CREATE OR ALTER PROCEDURE usp_Cliente_Listar
    @Busqueda VARCHAR(150) = NULL,
    @Estado BIT = NULL,
    @Pagina INT = 1,
    @CantidadPorPagina INT = 8
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        IdCliente,
        TipoDocumento,
        NumeroDocumento,
        Nombres,
        Apellidos,
        Telefono,
        Email,
        Direccion,
        Estado,
        FechaCreacion,
        FechaActualizacion
    FROM Cliente
    WHERE
        (
            @Busqueda IS NULL
            OR @Busqueda = ''
            OR NumeroDocumento LIKE '%' + @Busqueda + '%'
            OR Nombres LIKE '%' + @Busqueda + '%'
            OR Apellidos LIKE '%' + @Busqueda + '%'
            OR CONCAT(Nombres, ' ', Apellidos)
                LIKE '%' + @Busqueda + '%'
            OR Email LIKE '%' + @Busqueda + '%'
        )
        AND
        (
            @Estado IS NULL
            OR Estado = @Estado
        )
    ORDER BY IdCliente DESC
    OFFSET (@Pagina - 1) * @CantidadPorPagina ROWS
    FETCH NEXT @CantidadPorPagina ROWS ONLY;
END;
GO
CREATE OR ALTER PROCEDURE usp_Cliente_Contar
    @Busqueda VARCHAR(150) = NULL,
    @Estado BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*) AS Total
    FROM Cliente
    WHERE
        (
            @Busqueda IS NULL
            OR @Busqueda = ''
            OR NumeroDocumento LIKE '%' + @Busqueda + '%'
            OR Nombres LIKE '%' + @Busqueda + '%'
            OR Apellidos LIKE '%' + @Busqueda + '%'
            OR CONCAT(Nombres, ' ', Apellidos)
                LIKE '%' + @Busqueda + '%'
            OR Email LIKE '%' + @Busqueda + '%'
        )
        AND
        (
            @Estado IS NULL
            OR Estado = @Estado
        );
END;
GO
CREATE OR ALTER PROCEDURE usp_Cliente_ObtenerPorId
    @IdCliente INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        IdCliente,
        TipoDocumento,
        NumeroDocumento,
        Nombres,
        Apellidos,
        Telefono,
        Email,
        Direccion,
        Estado,
        FechaCreacion,
        FechaActualizacion
    FROM Cliente
    WHERE IdCliente = @IdCliente;
END;
GO
CREATE OR ALTER PROCEDURE usp_Cliente_Registrar
    @TipoDocumento VARCHAR(10),
    @NumeroDocumento VARCHAR(20),
    @Nombres VARCHAR(100),
    @Apellidos VARCHAR(100),
    @Telefono VARCHAR(20) = NULL,
    @Email VARCHAR(150) = NULL,
    @Direccion VARCHAR(250) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Cliente
    (
        TipoDocumento,
        NumeroDocumento,
        Nombres,
        Apellidos,
        Telefono,
        Email,
        Direccion,
        Estado,
        FechaCreacion
    )
    VALUES
    (
        @TipoDocumento,
        @NumeroDocumento,
        @Nombres,
        @Apellidos,
        @Telefono,
        @Email,
        @Direccion,
        1,
        GETDATE()
    );
END;
GO
CREATE OR ALTER PROCEDURE usp_Cliente_Actualizar
    @IdCliente INT,
    @TipoDocumento VARCHAR(10),
    @NumeroDocumento VARCHAR(20),
    @Nombres VARCHAR(100),
    @Apellidos VARCHAR(100),
    @Telefono VARCHAR(20) = NULL,
    @Email VARCHAR(150) = NULL,
    @Direccion VARCHAR(250) = NULL,
    @Estado BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Cliente
    SET
        TipoDocumento = @TipoDocumento,
        NumeroDocumento = @NumeroDocumento,
        Nombres = @Nombres,
        Apellidos = @Apellidos,
        Telefono = @Telefono,
        Email = @Email,
        Direccion = @Direccion,
        Estado = @Estado,
        FechaActualizacion = GETDATE()
    WHERE IdCliente = @IdCliente;
END;
GO
CREATE OR ALTER PROCEDURE usp_Cliente_EliminarLogico
    @IdCliente INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Cliente
    SET
        Estado = 0,
        FechaActualizacion = GETDATE()
    WHERE IdCliente = @IdCliente
      AND Estado = 1;
END;
GO
CREATE OR ALTER PROCEDURE usp_Cliente_Reactivar
    @IdCliente INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Cliente
    SET
        Estado = 1,
        FechaActualizacion = GETDATE()
    WHERE IdCliente = @IdCliente
      AND Estado = 0;
END;
GO
CREATE OR ALTER PROCEDURE usp_Cliente_BuscarPorDocumento
    @NumeroDocumento VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        IdCliente,
        TipoDocumento,
        NumeroDocumento,
        Nombres,
        Apellidos,
        Telefono,
        Email,
        Direccion,
        Estado,
        FechaCreacion,
        FechaActualizacion
    FROM Cliente
    WHERE NumeroDocumento = @NumeroDocumento
      AND Estado = 1;
END;
GO
CREATE OR ALTER PROCEDURE usp_Usuario_ObtenerPorEmail
    @Email VARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        u.IdUsuario,
        u.Nombres,
        u.Apellidos,
        u.Email,
        u.PasswordHash,
        u.IdRol,
        r.Nombre AS NombreRol,
        u.Estado,
        u.FechaCreacion,
        u.FechaActualizacion
    FROM Usuario u
    INNER JOIN Rol r
        ON u.IdRol = r.IdRol
    WHERE u.Email = @Email;
END;
GO
CREATE OR ALTER PROCEDURE usp_Usuario_Registrar
    @Nombres VARCHAR(100),
    @Apellidos VARCHAR(100),
    @Email VARCHAR(150),
    @PasswordHash VARCHAR(500),
    @IdRol INT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Usuario
    (
        Nombres,
        Apellidos,
        Email,
        PasswordHash,
        IdRol,
        Estado,
        FechaCreacion
    )
    VALUES
    (
        @Nombres,
        @Apellidos,
        @Email,
        @PasswordHash,
        @IdRol,
        1,
        GETDATE()
    );
    SELECT CAST(SCOPE_IDENTITY() AS INT);
END;
GO
CREATE OR ALTER PROCEDURE usp_Usuario_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        u.IdUsuario,
        u.Nombres,
        u.Apellidos,
        u.Email,
        u.PasswordHash,
        u.IdRol,
        r.Nombre AS NombreRol,
        u.Estado,
        u.FechaCreacion,
        u.FechaActualizacion
    FROM Usuario u
    INNER JOIN Rol r
        ON u.IdRol = r.IdRol
    ORDER BY u.IdUsuario DESC;
END;
GO
CREATE OR ALTER PROCEDURE usp_Usuario_ObtenerPorId
    @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        u.IdUsuario,
        u.Nombres,
        u.Apellidos,
        u.Email,
        u.PasswordHash,
        u.IdRol,
        r.Nombre AS NombreRol,
        u.Estado,
        u.FechaCreacion,
        u.FechaActualizacion
    FROM Usuario u
    INNER JOIN Rol r
        ON u.IdRol = r.IdRol
    WHERE u.IdUsuario = @IdUsuario;
END;
GO
CREATE OR ALTER PROCEDURE usp_Usuario_Actualizar
    @IdUsuario INT,
    @Nombres VARCHAR(100),
    @Apellidos VARCHAR(100),
    @Email VARCHAR(150),
    @PasswordHash VARCHAR(500) = NULL,
    @IdRol INT,
    @Estado BIT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Usuario
    SET
        Nombres = @Nombres,
        Apellidos = @Apellidos,
        Email = @Email,
        IdRol = @IdRol,
        Estado = @Estado,
        FechaActualizacion = GETDATE(),

        PasswordHash =
            CASE
                WHEN @PasswordHash IS NULL
                    THEN PasswordHash
                ELSE @PasswordHash
            END

    WHERE IdUsuario = @IdUsuario;
END;
GO
CREATE OR ALTER PROCEDURE usp_Usuario_Desactivar
    @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Usuario
    SET
        Estado = 0,
        FechaActualizacion = GETDATE()
    WHERE IdUsuario = @IdUsuario;
END;
GO
CREATE OR ALTER PROCEDURE usp_Usuario_Reactivar
    @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Usuario
    SET
        Estado = 1,
        FechaActualizacion = GETDATE()
    WHERE IdUsuario = @IdUsuario;
END;
GO
CREATE OR ALTER PROCEDURE usp_Venta_BuscarProductos
    @Busqueda VARCHAR(150) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP 10
        p.IdProducto,
        p.Nombre,
        p.Precio,
        p.Stock,
        p.StockMinimo,
        p.Imagen,
        c.Nombre AS Categoria,
        m.Nombre AS Marca
    FROM Producto p
    INNER JOIN Categoria c
        ON p.IdCategoria = c.IdCategoria
    INNER JOIN Marca m
        ON p.IdMarca = m.IdMarca
    WHERE
        p.Estado = 1
        AND p.Stock > 0
        AND
        (
            @Busqueda IS NULL
            OR @Busqueda = ''
            OR p.Nombre LIKE '%' + @Busqueda + '%'
            OR c.Nombre LIKE '%' + @Busqueda + '%'
            OR m.Nombre LIKE '%' + @Busqueda + '%'
        )
    ORDER BY p.Nombre;
END;
GO
CREATE OR ALTER PROCEDURE usp_Venta_ObtenerProducto
    @IdProducto INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        IdProducto,
        Nombre,
        Precio,
        Stock,
        Estado
    FROM Producto
    WHERE IdProducto = @IdProducto;
END;
GO
CREATE OR ALTER PROCEDURE usp_Venta_Registrar
    @IdCliente INT = NULL,
    @IdUsuario INT,
    @MetodoPago VARCHAR(30),
    @Total DECIMAL(10,2),
    @IdVenta INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Venta
    (
        IdCliente,
        IdUsuario,
        FechaVenta,
        MetodoPago,
        Total,
        Estado
    )
    VALUES
    (
        @IdCliente,
        @IdUsuario,
        GETDATE(),
        @MetodoPago,
        @Total,
        'REGISTRADA'
    );
    SET @IdVenta = CONVERT(INT, SCOPE_IDENTITY());
END;
GO
CREATE OR ALTER PROCEDURE usp_DetalleVenta_Registrar
    @IdVenta INT,
    @IdProducto INT,
    @Cantidad INT,
    @PrecioUnitario DECIMAL(10,2),
    @Subtotal DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO DetalleVenta
    (
        IdVenta,
        IdProducto,
        Cantidad,
        PrecioUnitario,
        Subtotal
    )
    VALUES
    (
        @IdVenta,
        @IdProducto,
        @Cantidad,
        @PrecioUnitario,
        @Subtotal
    );
END;
GO
CREATE OR ALTER PROCEDURE usp_Producto_DescontarStock
    @IdProducto INT,
    @Cantidad INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Producto
    SET
        Stock = Stock - @Cantidad,
        FechaActualizacion = GETDATE()
    WHERE
        IdProducto = @IdProducto
        AND Estado = 1
        AND Stock >= @Cantidad;
END;
GO
CREATE OR ALTER PROCEDURE usp_Venta_Listar
    @Busqueda VARCHAR(150) = NULL,
    @Pagina INT = 1,
    @CantidadPorPagina INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        v.IdVenta,
        v.FechaVenta,
        CASE
            WHEN v.IdCliente IS NULL
                THEN 'Público general'
            ELSE CONCAT(c.Nombres, ' ', c.Apellidos)
        END AS Cliente,
        c.NumeroDocumento,
        CONCAT(u.Nombres, ' ', u.Apellidos) AS Usuario,
        v.MetodoPago,
        v.Total,
        v.Estado
    FROM Venta v
    LEFT JOIN Cliente c
        ON v.IdCliente = c.IdCliente
    INNER JOIN Usuario u
        ON v.IdUsuario = u.IdUsuario
    WHERE
        (
            @Busqueda IS NULL
            OR @Busqueda = ''
            OR CONVERT(VARCHAR, v.IdVenta)
                LIKE '%' + @Busqueda + '%'
            OR c.NumeroDocumento
                LIKE '%' + @Busqueda + '%'
            OR c.Nombres
                LIKE '%' + @Busqueda + '%'
            OR c.Apellidos
                LIKE '%' + @Busqueda + '%'
        )
    ORDER BY v.IdVenta DESC
    OFFSET (@Pagina - 1) * @CantidadPorPagina ROWS
    FETCH NEXT @CantidadPorPagina ROWS ONLY;
END;
GO
CREATE OR ALTER PROCEDURE usp_Venta_Contar
    @Busqueda VARCHAR(150) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*) AS Total
    FROM Venta v
    LEFT JOIN Cliente c
        ON v.IdCliente = c.IdCliente
    WHERE
        (
            @Busqueda IS NULL
            OR @Busqueda = ''
            OR CONVERT(VARCHAR, v.IdVenta)
                LIKE '%' + @Busqueda + '%'
            OR c.NumeroDocumento
                LIKE '%' + @Busqueda + '%'
            OR c.Nombres
                LIKE '%' + @Busqueda + '%'
            OR c.Apellidos
                LIKE '%' + @Busqueda + '%'
        );
END;
GO
CREATE OR ALTER PROCEDURE usp_Venta_ObtenerPorId
    @IdVenta INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        v.IdVenta,
        v.FechaVenta,
        v.MetodoPago,
        v.Total,
        v.Estado,
        c.IdCliente,
        c.TipoDocumento,
        c.NumeroDocumento,
        c.Nombres,
        c.Apellidos,
        u.IdUsuario,
        CONCAT(
            u.Nombres,
            ' ',
            u.Apellidos
        ) AS Usuario
    FROM Venta v
    LEFT JOIN Cliente c
        ON v.IdCliente = c.IdCliente
    INNER JOIN Usuario u
        ON v.IdUsuario = u.IdUsuario
    WHERE v.IdVenta = @IdVenta;
    SELECT
        dv.IdDetalleVenta,
        dv.IdProducto,
        p.Nombre AS Producto,
        dv.Cantidad,
        dv.PrecioUnitario,
        dv.Subtotal
    FROM DetalleVenta dv
    INNER JOIN Producto p
        ON dv.IdProducto = p.IdProducto
    WHERE dv.IdVenta = @IdVenta
    ORDER BY dv.IdDetalleVenta;
END;
GO
CREATE OR ALTER PROCEDURE usp_Reporte_VentasPorFecha_Excel
    @Desde DATE,
    @Hasta DATE
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        v.IdVenta,
        v.FechaVenta,
        CASE
            WHEN c.IdCliente IS NULL
                THEN 'Venta sin cliente'
            ELSE CONCAT(c.Nombres, ' ', c.Apellidos)
        END AS Cliente,
        CONCAT(
            u.Nombres,
            ' ',
            u.Apellidos
        ) AS Usuario,
        v.MetodoPago,
        v.Total,
        v.Estado
    FROM Venta v
    LEFT JOIN Cliente c
        ON v.IdCliente = c.IdCliente
    INNER JOIN Usuario u
        ON v.IdUsuario = u.IdUsuario
    WHERE
        v.FechaVenta >= @Desde
        AND v.FechaVenta < DATEADD(DAY, 1, @Hasta)
    ORDER BY
        v.FechaVenta DESC;
END;
GO
CREATE OR ALTER PROCEDURE usp_Reporte_VentasPorFecha
    @Desde DATE,
    @Hasta DATE,
    @Pagina INT = 1,
    @PageSize INT = 10
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Offset INT;

    SET @Offset = (@Pagina - 1) * @PageSize;


    -- =========================================
    -- VENTAS DE LA PÁGINA ACTUAL
    -- =========================================

    SELECT
        v.IdVenta,
        v.FechaVenta,

        CASE
            WHEN c.IdCliente IS NULL
                THEN 'Venta sin cliente'
            ELSE CONCAT(c.Nombres, ' ', c.Apellidos)
        END AS Cliente,

        CONCAT(
            u.Nombres,
            ' ',
            u.Apellidos
        ) AS Usuario,

        v.MetodoPago,
        v.Total,
        v.Estado

    FROM Venta v

    LEFT JOIN Cliente c
        ON v.IdCliente = c.IdCliente

    INNER JOIN Usuario u
        ON v.IdUsuario = u.IdUsuario

    WHERE
        v.FechaVenta >= @Desde
        AND v.FechaVenta < DATEADD(DAY, 1, @Hasta)

    ORDER BY
        v.FechaVenta DESC,
        v.IdVenta DESC

    OFFSET @Offset ROWS
    FETCH NEXT @PageSize ROWS ONLY;


    -- =========================================
    -- RESUMEN DEL RANGO COMPLETO
    -- =========================================

    SELECT
        COUNT(*) AS TotalRegistros,
        ISNULL(SUM(v.Total), 0) AS TotalVendido

    FROM Venta v

    WHERE
        v.FechaVenta >= @Desde
        AND v.FechaVenta < DATEADD(DAY, 1, @Hasta);

END;
GO
CREATE OR ALTER PROCEDURE usp_Reporte_ProductosMasVendidos
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        p.IdProducto,
        p.Nombre AS Producto,
        SUM(dv.Cantidad) AS CantidadVendida,
        SUM(dv.Subtotal) AS TotalGenerado
    FROM DetalleVenta dv
    INNER JOIN Venta v
        ON dv.IdVenta = v.IdVenta
    INNER JOIN Producto p
        ON dv.IdProducto = p.IdProducto
    WHERE v.Estado = 'REGISTRADA'
    GROUP BY
        p.IdProducto,
        p.Nombre
    ORDER BY
        CantidadVendida DESC;
END;
GO
CREATE OR ALTER PROCEDURE usp_Reporte_VentasPorMetodoPago
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        v.MetodoPago,
        COUNT(v.IdVenta) AS CantidadVentas,
        SUM(v.Total) AS TotalGenerado
    FROM Venta v
    WHERE v.Estado = 'REGISTRADA'
    GROUP BY
        v.MetodoPago
    ORDER BY
        TotalGenerado DESC;
END;
GO
INSERT INTO Categoria (Nombre)
VALUES
('Arroz y menestras'),
('Aceites y condimentos'),
('Conservas'),
('Lácteos'),
('Bebidas'),
('Galletas y snacks'),
('Limpieza del hogar'),
('Cuidado personal'),
('Desayunos'),
('Pastas y harinas'),
('Dulces'),
('Productos frescos'),
('Panadería'),
('Mascotas'),
('Otros');
GO
INSERT INTO Marca (Nombre)
VALUES
('Costeño'),
('Paisana'),
('Primor'),
('Gloria'),
('Laive'),
('Florida'),
('Coca-Cola'),
('San Jorge'),
('Bolívar'),
('Sapolio'),
('Don Vittorio'),
('Nescafé'),
('Field'),
('Molitalia'),
('Pura Vida');
GO
INSERT INTO Producto
(
    Nombre,
    Descripcion,
    Precio,
    Stock,
    Estado,
    IdCategoria,
    IdMarca,
    Imagen,
    StockMinimo
)
VALUES
(
    'Arroz Costeño superior 5 kg',
    'Arroz extra seleccionado, bolsa de 5 kg',
    24.90,
    15,
    1,
    1,
    1,
    NULL,
    5
),

(
    'Lenteja Paisana 500 g',
    'Lenteja seleccionada para la comida diaria',
    4.80,
    10,
    1,
    1,
    2,
    NULL,
    5
),

(
    'Aceite Primor vegetal 1 L',
    'Aceite vegetal de uso doméstico, botella de 1 litro',
    9.50,
    25,
    1,
    2,
    3,
    NULL,
    5
),

(
    'Gaseosa Coca-Cola 1.5 L',
    'Bebida gaseosa familiar retornable',
    6.90,
    20,
    1,
    5,
    7,
    NULL,
    5
),

(
    'Leche Gloria evaporada 400 g',
    'Leche evaporada entera en lata',
    4.20,
    8,
    1,
    4,
    4,
    NULL,
    3
),

(
    'Yogurt Laive fresa 1 kg',
    'Yogurt sabor fresa en botella familiar',
    8.90,
    6,
    1,
    4,
    5,
    NULL,
    2
),

(
    'Atún Florida en aceite 170 g',
    'Conserva de atún en aceite vegetal',
    6.50,
    12,
    1,
    3,
    6,
    NULL,
    4
),

(
    'Detergente Bolívar 800 g',
    'Detergente en polvo para lavado de ropa',
    12.90,
    18,
    1,
    7,
    9,
    NULL,
    5
),

(
    'Galletas Field vainilla 6 unidades',
    'Paquete familiar de galletas sabor vainilla',
    4.50,
    22,
    1,
    6,
    7,
    NULL,
    5
),

(
    'Galletas San Jorge soda 7 unidades',
    'Galletas de soda crocantes en paquete familiar',
    4.20,
    14,
    1,
    6,
    8,
    NULL,
    4
),

(
    'Fideos Don Vittorio spaghetti 500 g',
    'Pasta de trigo duro para cuatro porciones',
    4.80,
    11,
    1,
    10,
    11,
    NULL,
    4
),

(
    'Shampoo familiar 750 ml',
    'Shampoo para uso diario en presentación familiar',
    14.90,
    9,
    1,
    8,
    10,
    NULL,
    3
),

(
    'Café Nescafé Tradición 100 g',
    'Café instantáneo en frasco de 100 gramos',
    12.50,
    7,
    1,
    9,
    12,
    NULL,
    2
),

(
    'Leche Pura Vida 395 g',
    'Mezcla láctea evaporada en lata',
    3.90,
    10,
    1,
    4,
    15,
    NULL,
    3
),

(
    'Galletas Field Doña Pepa 6 unidades',
    'Galletas bañadas con chocolate y grageas',
    3.50,
    30,
    1,
    6,
    13,
    NULL,
    8
);
GO
INSERT INTO Cliente
(
    TipoDocumento,
    NumeroDocumento,
    Nombres,
    Apellidos,
    Telefono,
    Email,
    Direccion,
    Estado
)
VALUES
(
    'DNI',
    '70000001',
    'Carlos',
    'Ramirez Torres',
    '987654321',
    'carlos.ramirez@gmail.com',
    'Av. España 101',
    1
),
(
    'DNI',
    '70000002',
    'Maria',
    'Gonzales Perez',
    '987654322',
    'maria.gonzales@gmail.com',
    'Calle Comercio 202, Ascope',
    1
),
(
    'DNI',
    '70000003',
    'Luis',
    'Fernandez Castro',
    '987654323',
    'luis.fernandez@gmail.com',
    'Jr. Bolognesi 303, Ascope',
    1
),
(
    'DNI',
    '70000004',
    'Ana',
    'Rodriguez Silva',
    '987654324',
    'ana.rodriguez@gmail.com',
    'Jr. Grau 404',
    1
),
(
    'DNI',
    '70000005',
    'Jorge',
    'Martinez Lopez',
    '987654325',
    'jorge.martinez@gmail.com',
    'Sector La Estación 505, Ascope',
    1
),
(
    'DNI',
    '70000006',
    'Lucia',
    'Vasquez Diaz',
    '987654326',
    'lucia.vasquez@gmail.com',
    'Jr. Union 606',
    1
),
(
    'DNI',
    '70000007',
    'Pedro',
    'Castillo Ramos',
    '987654327',
    'pedro.castillo@gmail.com',
    'Calle Progreso 707, Ascope',
    1
),
(
    'DNI',
    '70000008',
    'Sofia',
    'Morales Ruiz',
    '987654328',
    'sofia.morales@gmail.com',
    'Jr. Bolognesi 808',
    1
),
(
    'DNI',
    '70000009',
    'Diego',
    'Herrera Flores',
    '987654329',
    'diego.herrera@gmail.com',
    'Av. España 909',
    1
),
(
    'DNI',
    '70000010',
    'Valeria',
    'Sanchez Mendoza',
    '987654330',
    'valeria.sanchez@gmail.com',
    'Jr. Pizarro 100',
    1
),
(
    'DNI',
    '70000011',
    'Miguel',
    'Torres Navarro',
    '987654331',
    'miguel.torres@gmail.com',
    'Av. Larco 110',
    1
),
(
    'DNI',
    '70000012',
    'Daniela',
    'Rojas Castillo',
    '987654332',
    'daniela.rojas@gmail.com',
    'Jr. Independencia 120',
    1
),
(
    'DNI',
    '70000013',
    'Fernando',
    'Mendoza Salazar',
    '987654333',
    'fernando.mendoza@gmail.com',
    'Av. America 130',
    1
),
(
    'DNI',
    '70000014',
    'Camila',
    'Ortiz Ramirez',
    '987654334',
    'camila.ortiz@gmail.com',
    'Jr. Grau 140',
    1
),
(
    'DNI',
    '70000015',
    'Andres',
    'Navarro Perez',
    '987654335',
    'andres.navarro@gmail.com',
    'Av. Mansiche 150',
    1
);
GO
INSERT INTO Rol (Nombre)
VALUES
('ADMIN'),
('VENDEDOR');
GO
INSERT INTO Usuario
(
    Nombres,
    Apellidos,
    Email,
    PasswordHash,
    IdRol,
    Estado
)
VALUES
(
    'Humberto',
    'Dávalos',
    'admin@nazareth.pe',
    'AQAAAAIAAYagAAAAEGUnhoBYRZRuBLiHE9qYcDPwMjQRCW1/Qm4NYhHkah4TlBYAE3NcJRr7L9i2YwJ1mQ==',
    1,
    1
);
GO
INSERT INTO Venta
(
    IdCliente,
    IdUsuario,
    FechaVenta,
    MetodoPago,
    Total,
    Estado
)
VALUES
(1,  1, DATEADD(DAY, -15, GETDATE()), 'EFECTIVO',  24.90,  'REGISTRADA'),
(2,  1, DATEADD(DAY, -14, GETDATE()), 'YAPE',      4.80, 'REGISTRADA'),
(3,  1, DATEADD(DAY, -13, GETDATE()), 'PLIN',        19.00, 'REGISTRADA'),
(4,  1, DATEADD(DAY, -12, GETDATE()), 'TARJETA',   4.20, 'REGISTRADA'),
(5,  1, DATEADD(DAY, -11, GETDATE()), 'EFECTIVO',   6.50, 'REGISTRADA'),
(6,  1, DATEADD(DAY, -10, GETDATE()), 'YAPE',        25.80, 'REGISTRADA'),
(7,  1, DATEADD(DAY, -9, GETDATE()),  'PLIN',       12.50, 'REGISTRADA'),
(8,  1, DATEADD(DAY, -8, GETDATE()),  'TARJETA',    3.90, 'REGISTRADA'),
(9,  1, DATEADD(DAY, -7, GETDATE()),  'EFECTIVO',     7.00, 'REGISTRADA'),
(10, 1, DATEADD(DAY, -6, GETDATE()),  'YAPE',         9.00, 'REGISTRADA'),
(11, 1, DATEADD(DAY, -5, GETDATE()),  'TARJETA',    4.80, 'REGISTRADA'),
(12, 1, DATEADD(DAY, -4, GETDATE()),  'EFECTIVO',   14.90, 'REGISTRADA'),
(13, 1, DATEADD(DAY, -3, GETDATE()),  'PLIN',       12.90, 'REGISTRADA'),
(14, 1, DATEADD(DAY, -2, GETDATE()),  'TARJETA',    12.50, 'REGISTRADA'),
(15, 1, DATEADD(DAY, -1, GETDATE()),  'YAPE',       4.20, 'REGISTRADA');
GO
INSERT INTO DetalleVenta
(
    IdVenta,
    IdProducto,
    Cantidad,
    PrecioUnitario,
    Subtotal
)
VALUES
(1,  1, 1, 24.90, 24.90),
(2,  2, 1, 4.80, 4.80),
(3,  3, 2, 9.50, 19.00),
(4,  5, 1, 4.20, 4.20),
(5,  7, 1, 6.50, 6.50),
(6,  8, 2, 12.90, 25.80),
(7,  13, 1, 12.50, 12.50),
(8,  14, 1, 3.90, 3.90),
(9,  15, 2, 3.50, 7.00),
(10, 9, 2, 4.50, 9.00),
(11, 11, 1, 4.80, 4.80),
(12, 12, 1, 14.90, 14.90),
(13, 8, 1, 12.90, 12.90),
(14, 13, 1, 12.50, 12.50),
(15, 5, 1, 4.20, 4.20);
GO