namespace DSW_3P_EX.DTOs;
public record ResumenAdminDto(int TotalPedidos, decimal VentasTotales,
    int CantidadProductosStockBajo, List<ProductoDto> ProductosStockBajo);