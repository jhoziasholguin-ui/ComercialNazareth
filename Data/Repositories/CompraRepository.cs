using ComercialNazareth.Data.Interfaces;
using ComercialNazareth.Models;
using ComercialNazareth.ViewModels;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ComercialNazareth.Data.Repositories;

public class CompraRepository : ICompraRepository
{
    private readonly string _cadenaConexion;

    public CompraRepository(IConfiguration configuration)
    {
        _cadenaConexion = configuration.GetConnectionString("CadenaSQL")
            ?? throw new InvalidOperationException("No se encontró CadenaSQL.");
    }

    public async Task<List<CompraViewModel>> ListarComprasAsync()
    {
        const string sql = """
            SELECT TOP (200) c.IdCompra, c.FechaCompra, pr.RazonSocial AS Proveedor,
                   p.Nombre AS Producto, c.Cantidad, c.CostoUnitario,
                   c.Total, c.Observacion
            FROM Compra c
            INNER JOIN Proveedor pr ON pr.IdProveedor = c.IdProveedor
            INNER JOIN Producto p ON p.IdProducto = c.IdProducto
            ORDER BY c.FechaCompra DESC, c.IdCompra DESC;
            """;
        var lista = new List<CompraViewModel>();
        await using var cn = new SqlConnection(_cadenaConexion);
        await using var cmd = new SqlCommand(sql, cn);
        await cn.OpenAsync();
        await using var dr = await cmd.ExecuteReaderAsync();
        while (await dr.ReadAsync())
        {
            lista.Add(new CompraViewModel
            {
                IdCompra = dr.GetInt32(0), FechaCompra = dr.GetDateTime(1),
                Proveedor = dr.GetString(2), Producto = dr.GetString(3),
                Cantidad = dr.GetInt32(4), CostoUnitario = dr.GetDecimal(5),
                Total = dr.GetDecimal(6), Observacion = dr.IsDBNull(7) ? null : dr.GetString(7)
            });
        }
        return lista;
    }

    public async Task<List<Proveedor>> ListarProveedoresAsync(bool soloActivos = true)
    {
        const string sql = "SELECT IdProveedor, RazonSocial, Ruc, Telefono, Estado FROM Proveedor WHERE (@SoloActivos = 0 OR Estado = 1) ORDER BY RazonSocial;";
        var lista = new List<Proveedor>();
        await using var cn = new SqlConnection(_cadenaConexion);
        await using var cmd = new SqlCommand(sql, cn);
        cmd.Parameters.Add("@SoloActivos", SqlDbType.Bit).Value = soloActivos;
        await cn.OpenAsync();
        await using var dr = await cmd.ExecuteReaderAsync();
        while (await dr.ReadAsync()) lista.Add(LeerProveedor(dr));
        return lista;
    }

    public async Task<List<Producto>> ListarProductosAsync()
    {
        const string sql = "SELECT IdProducto, Nombre, Stock, StockMinimo, FechaVencimiento FROM Producto WHERE Estado = 1 ORDER BY Nombre;";
        var lista = new List<Producto>();
        await using var cn = new SqlConnection(_cadenaConexion);
        await using var cmd = new SqlCommand(sql, cn);
        await cn.OpenAsync();
        await using var dr = await cmd.ExecuteReaderAsync();
        while (await dr.ReadAsync()) lista.Add(new Producto
        {
            IdProducto = dr.GetInt32(0), Nombre = dr.GetString(1), Stock = dr.GetInt32(2),
            StockMinimo = dr.GetInt32(3), FechaVencimiento = dr.IsDBNull(4) ? null : dr.GetDateTime(4)
        });
        return lista;
    }

    public async Task<int> RegistrarCompraAsync(CompraCreateViewModel compra)
    {
        const string insertar = """
            INSERT INTO Compra (IdProveedor, IdProducto, Cantidad, CostoUnitario, Total, FechaCompra, Observacion)
            OUTPUT INSERTED.IdCompra
            SELECT @IdProveedor, @IdProducto, @Cantidad, @Costo, @Total, @Fecha, @Observacion
            FROM Proveedor WHERE IdProveedor = @IdProveedor AND Estado = 1;
            """;
        const string reponer = "UPDATE Producto SET Stock = Stock + @Cantidad, FechaActualizacion = GETDATE() WHERE IdProducto = @IdProducto AND Estado = 1;";

        await using var cn = new SqlConnection(_cadenaConexion);
        await cn.OpenAsync();
        await using var transaction = (SqlTransaction)await cn.BeginTransactionAsync(); // BEGIN TRANSACTION
        try
        {
            await using var cmdCompra = new SqlCommand(insertar, cn, transaction);
            cmdCompra.Parameters.AddWithValue("@IdProveedor", compra.IdProveedor);
            cmdCompra.Parameters.AddWithValue("@IdProducto", compra.IdProducto);
            cmdCompra.Parameters.AddWithValue("@Cantidad", compra.Cantidad);
            cmdCompra.Parameters.AddWithValue("@Costo", compra.CostoUnitario);
            cmdCompra.Parameters.AddWithValue("@Total", compra.Cantidad * compra.CostoUnitario);
            cmdCompra.Parameters.AddWithValue("@Fecha", compra.FechaCompra.Date);
            cmdCompra.Parameters.AddWithValue("@Observacion", (object?)compra.Observacion ?? DBNull.Value);
            object? idGenerado = await cmdCompra.ExecuteScalarAsync();
            if (idGenerado is null) throw new InvalidOperationException("El proveedor no está disponible.");
            int id = Convert.ToInt32(idGenerado);

            await using var cmdStock = new SqlCommand(reponer, cn, transaction);
            cmdStock.Parameters.AddWithValue("@Cantidad", compra.Cantidad);
            cmdStock.Parameters.AddWithValue("@IdProducto", compra.IdProducto);
            if (await cmdStock.ExecuteNonQueryAsync() != 1) throw new InvalidOperationException("El producto no está disponible.");

            await transaction.CommitAsync();
            return id;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<InventarioViewModel> ObtenerAlertasAsync()
    {
        const string sql = """
            SELECT IdProducto, Nombre, Stock, StockMinimo, FechaVencimiento
            FROM Producto WHERE Estado = 1 AND Stock <= StockMinimo ORDER BY Stock, Nombre;
            SELECT IdProducto, Nombre, Stock, StockMinimo, FechaVencimiento
            FROM Producto WHERE Estado = 1 AND FechaVencimiento BETWEEN CAST(GETDATE() AS date) AND DATEADD(day, 30, CAST(GETDATE() AS date))
            ORDER BY FechaVencimiento, Nombre;
            """;
        var vm = new InventarioViewModel();
        await using var cn = new SqlConnection(_cadenaConexion);
        await using var cmd = new SqlCommand(sql, cn);
        await cn.OpenAsync();
        await using var dr = await cmd.ExecuteReaderAsync();
        while (await dr.ReadAsync()) vm.StockBajo.Add(LeerAlerta(dr));
        await dr.NextResultAsync();
        while (await dr.ReadAsync()) vm.PorVencer.Add(LeerAlerta(dr));
        return vm;
    }

    public async Task<ResumenDiarioViewModel> ObtenerResumenDiarioAsync()
    {
        const string sql = """
            SELECT COUNT(*) AS VentasHoy, COALESCE(SUM(Total), 0) AS TotalHoy
            FROM Venta WHERE CAST(FechaVenta AS date) = CAST(GETDATE() AS date) AND Estado = 'REGISTRADA';
            SELECT COALESCE(SUM(Total), 0) AS ComprasDelMes FROM Compra
            WHERE YEAR(FechaCompra) = YEAR(GETDATE()) AND MONTH(FechaCompra) = MONTH(GETDATE());
            """;
        var resumen = new ResumenDiarioViewModel();
        await using var cn = new SqlConnection(_cadenaConexion);
        await using var cmd = new SqlCommand(sql, cn);
        await cn.OpenAsync();
        await using var dr = await cmd.ExecuteReaderAsync();
        if (await dr.ReadAsync()) { resumen.VentasHoy = dr.GetInt32(0); resumen.TotalHoy = dr.GetDecimal(1); }
        await dr.NextResultAsync();
        if (await dr.ReadAsync()) resumen.ComprasDelMes = dr.GetDecimal(0);
        return resumen;
    }

    public async Task<int> RegistrarProveedorAsync(Proveedor p)
    {
        const string sql = "INSERT INTO Proveedor (RazonSocial, Ruc, Telefono, Estado) OUTPUT INSERTED.IdProveedor VALUES (@Nombre,@Ruc,@Telefono,1);";
        await using var cn = new SqlConnection(_cadenaConexion); await using var cmd = new SqlCommand(sql, cn);
        AgregarProveedor(cmd, p); await cn.OpenAsync(); return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public async Task<Proveedor?> ObtenerProveedorAsync(int id)
    {
        const string sql = "SELECT IdProveedor, RazonSocial, Ruc, Telefono, Estado FROM Proveedor WHERE IdProveedor=@Id;";
        await using var cn = new SqlConnection(_cadenaConexion); await using var cmd = new SqlCommand(sql, cn);
        cmd.Parameters.AddWithValue("@Id", id); await cn.OpenAsync(); await using var dr = await cmd.ExecuteReaderAsync();
        return await dr.ReadAsync() ? LeerProveedor(dr) : null;
    }

    public async Task<bool> ActualizarProveedorAsync(Proveedor p)
    {
        const string sql = "UPDATE Proveedor SET RazonSocial=@Nombre,Ruc=@Ruc,Telefono=@Telefono,Estado=@Estado WHERE IdProveedor=@Id;";
        await using var cn = new SqlConnection(_cadenaConexion); await using var cmd = new SqlCommand(sql, cn);
        AgregarProveedor(cmd, p); cmd.Parameters.AddWithValue("@Estado", p.Estado); cmd.Parameters.AddWithValue("@Id", p.IdProveedor);
        await cn.OpenAsync(); return await cmd.ExecuteNonQueryAsync() == 1;
    }

    public async Task<bool> CambiarEstadoProveedorAsync(int id, bool estado)
    {
        const string sql = "UPDATE Proveedor SET Estado=@Estado WHERE IdProveedor=@Id;";
        await using var cn = new SqlConnection(_cadenaConexion); await using var cmd = new SqlCommand(sql, cn);
        cmd.Parameters.AddWithValue("@Estado", estado); cmd.Parameters.AddWithValue("@Id", id); await cn.OpenAsync();
        return await cmd.ExecuteNonQueryAsync() == 1;
    }

    private static ProductoAlertaViewModel LeerAlerta(SqlDataReader dr) => new()
    {
        IdProducto = dr.GetInt32(0), Nombre = dr.GetString(1), Stock = dr.GetInt32(2),
        StockMinimo = dr.GetInt32(3), FechaVencimiento = dr.IsDBNull(4) ? null : dr.GetDateTime(4)
    };

    private static Proveedor LeerProveedor(SqlDataReader dr) => new()
    {
        IdProveedor = dr.GetInt32(0), RazonSocial = dr.GetString(1),
        Ruc = dr.IsDBNull(2) ? null : dr.GetString(2), Telefono = dr.IsDBNull(3) ? null : dr.GetString(3), Estado = dr.GetBoolean(4)
    };

    private static void AgregarProveedor(SqlCommand cmd, Proveedor p)
    {
        cmd.Parameters.AddWithValue("@Nombre", p.RazonSocial);
        cmd.Parameters.AddWithValue("@Ruc", (object?)p.Ruc ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Telefono", (object?)p.Telefono ?? DBNull.Value);
    }
}
