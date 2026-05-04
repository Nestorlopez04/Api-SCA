namespace API_SCA.Models
{
    public class OfertaConPedidoSapDto
    {
        public string? Nombre { get; set; }
        public string? Codigo { get; set; }
        public string? NumCotizacion { get; set; }
        public string? NumArticulo { get; set; }
        public string? NumParte { get; set; }
        public string? Fabricante { get; set; }
        public string? Descripcion { get; set; }
        public decimal? Cantidad { get; set; }
        public decimal? Precio { get; set; }
        public string? Moneda { get; set; }
        public string? Fecha { get; set; }
        public string? NombreVendedor { get; set; }
        public string? NumOrdenVenta { get; set; }
        public string? FechaOrdenVenta { get; set; }
        public string? EstatusLineaOV { get; set; }
        public string? SlpCode { get; set; }
        public string? WhsCode { get; set; }

    }
}
