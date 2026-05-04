using API_SCA.Models;
using SAPbobsCOM;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace API_SCA.Services
{
    public class SapQueryService
    {
        private readonly SapConnection _sapConnection;
        private readonly FileLogger _logger;

        public SapQueryService(SapConnection sapConnection, FileLogger logger)
        {
            _sapConnection = sapConnection;
            _logger = logger;
        }

        public List<DestinatarioSapDto> ObtenerDestinatarios()
        {
            var resultado = new List<DestinatarioSapDto>();
            Company? company = null;
            Recordset? rs = null;

            try
            {
                company = _sapConnection.Connect();
                rs = (Recordset)company.GetBusinessObject(BoObjectTypes.BoRecordset);

                string query = @"SELECT
                                    T0.""SlpCode"",
                                    T0.""SlpName"",
                                    T1.""position"",
                                    T1.""email"",
                                    T1.""branch""
                                FROM OSLP T0
                                INNER JOIN OHEM T1 ON T0.""SlpCode"" = T1.""salesPrson""
                                WHERE T1.""position"" in (1,3,14)";

                _logger.Info("Ejecutando consulta de destinatarios en SAP...");
                rs.DoQuery(query);

                while (!rs.EoF)
                {
                    resultado.Add(new DestinatarioSapDto
                    {
                        SlpCode = rs.Fields.Item("SlpCode").Value?.ToString(),
                        SlpName = rs.Fields.Item("SlpName").Value?.ToString(),
                        Position = ParseInt(rs.Fields.Item("position").Value),
                        Email = rs.Fields.Item("email").Value?.ToString(),
                        Branch = rs.Fields.Item("branch").Value?.ToString()
                    });

                    rs.MoveNext();
                }

                _logger.Info($"Consulta SAP destinatarios ejecutada. Registros obtenidos: {resultado.Count}");
                return resultado;
            }
            finally
            {
                LiberarObjetos(company, rs); 
            }
        }

        public List<FabricanteArticuloDto> ObtenerFabricantesArticulos()
        {
            var resultado = new List<FabricanteArticuloDto>();
            Company company = null;
            Recordset rs = null;

            try
            {
                company = _sapConnection.Connect();
                rs = (Recordset)company.GetBusinessObject(BoObjectTypes.BoRecordset);

                string query = @"SELECT
                                T0.""ItemCode"" as ""NumArticulo"",
                                T1.""FirmName"" as ""Fabricante""
                            FROM OITM T0
                            LEFT JOIN OMRC T1 ON T1.""FirmCode"" = T0.""FirmCode""";

                rs.DoQuery(query);

                while (!rs.EoF)
                {
                    resultado.Add(new FabricanteArticuloDto
                    {
                        NumArticulo = rs.Fields.Item("NumArticulo").Value?.ToString(),
                        Fabricante = rs.Fields.Item("Fabricante").Value?.ToString()
                    });

                    rs.MoveNext();
                }

                return resultado;
            }
            finally
            {
                LiberarObjetos(company, rs);
            }
        }


        public List<OfertaConPedidoSapDto> ObtenerOfertasConPedido()
        {
            var resultado = new List<OfertaConPedidoSapDto>();
            Company? company = null;
            Recordset? rs = null;

            try
            {
                company = _sapConnection.Connect();
                rs = (Recordset)company.GetBusinessObject(BoObjectTypes.BoRecordset);

                string query = @"SELECT
                                    T0.""CardName"" as ""Nombre"",
                                    T0.""CardCode"" as ""Codigo"",
                                    SUBSTR_AFTER(T0.""U_webref"", '|') as ""NumCotizacion"",
                                    T1.""ItemCode"" as ""NumArticulo"",
                                    T3.""U_Numero_Parte"" as ""NumParte"",
                                    T7.""FirmName"" as ""Fabricante"",
                                    T1.""Dscription"" as ""Descripcion"",
                                    T1.""Quantity"" as ""Cantidad"",
                                    T1.""Price"" as ""Precio"",
                                    T1.""Currency"" as ""Moneda"",
                                    TO_DATE(SUBSTRING(SUBSTR_AFTER(T0.""U_webref"", '-'),1,6),'DDMMYY') as ""Fecha"",
                                    T2.""SlpName"" as ""NombreVendedor"",
                                    T0.""DocNum"" as ""NumOrdenVenta"",
                                    T0.""DocDate"" as ""FechaOrdenVenta"",
                                    MAP(T0.""CANCELED"",'Y','Cancelado',
                                        MAP(T1.""LineStatus"",'O','Abierto','Cerrado')) as ""EstatusLineaOV"",
                                    T2.""SlpCode"" as ""SlpCode"",
                                    T1.""WhsCode"" AS ""Almacen""
                                FROM ORDR T0
                                INNER JOIN RDR1 T1 ON T0.""DocEntry"" = T1.""DocEntry""
                                INNER JOIN OSLP T2 ON T0.""SlpCode"" = T2.""SlpCode""
                                INNER JOIN OITM T3 ON T1.""ItemCode"" = T3.""ItemCode""
                                LEFT JOIN OMRC T7 ON T7.""FirmCode"" = T3.""FirmCode""
                                WHERE T0.""DocDate"" >= ADD_DAYS(CURRENT_DATE, 1 - DAYOFMONTH(CURRENT_DATE))
                                  AND T0.""U_webref"" IS NOT NULL
                                  AND T0.""DocStatus"" NOT IN ('C')
                                  AND T0.""CANCELED"" NOT IN ('Y','C')
                                ORDER BY T0.""DocDate"" ASC, T0.""CreateTS"" ASC, T1.""LineNum"" ASC";

                _logger.Info("Ejecutando consulta de ofertas con pedido en SAP...");
                rs.DoQuery(query);

                while (!rs.EoF)
                {
                    resultado.Add(new OfertaConPedidoSapDto
                    {
                        Nombre = rs.Fields.Item("Nombre").Value?.ToString(),
                        Codigo = rs.Fields.Item("Codigo").Value?.ToString(),
                        NumCotizacion = rs.Fields.Item("NumCotizacion").Value?.ToString(),
                        NumArticulo = rs.Fields.Item("NumArticulo").Value?.ToString(),
                        NumParte = rs.Fields.Item("NumParte").Value?.ToString(),
                        Fabricante = rs.Fields.Item("Fabricante").Value?.ToString(),
                        Descripcion = rs.Fields.Item("Descripcion").Value?.ToString(),
                        Cantidad = ParseDecimal(rs.Fields.Item("Cantidad").Value),
                        Precio = ParseDecimal(rs.Fields.Item("Precio").Value),
                        Moneda = rs.Fields.Item("Moneda").Value?.ToString(),
                        Fecha = rs.Fields.Item("Fecha").Value?.ToString(),
                        NombreVendedor = rs.Fields.Item("NombreVendedor").Value?.ToString(),
                        NumOrdenVenta = rs.Fields.Item("NumOrdenVenta").Value?.ToString(),
                        FechaOrdenVenta = rs.Fields.Item("FechaOrdenVenta").Value?.ToString(),
                        EstatusLineaOV = rs.Fields.Item("EstatusLineaOV").Value?.ToString(),
                        SlpCode = rs.Fields.Item("SlpCode").Value?.ToString(),
                        WhsCode = rs.Fields.Item("Almacen").Value?.ToString()
                    });

                    rs.MoveNext();
                }

                _logger.Info($"Consulta SAP ofertas con pedido ejecutada. Registros obtenidos: {resultado.Count}");
                return resultado;
            }
            finally
            {
                LiberarObjetos(company, rs);
            }
        }

        private int ParseInt(object value)
        {
            if (value == null || value == DBNull.Value)
                return 0;

            int.TryParse(Convert.ToString(value), out int result);
            return result;
        }

        private decimal ParseDecimal(object value)
        {
            if (value == null || value == DBNull.Value)
                return 0m;

            decimal.TryParse(Convert.ToString(value), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal result);
            return result;
        }

        private void LiberarObjetos(Company company, Recordset rs)
        {
            if (rs != null)
            {
                Marshal.ReleaseComObject(rs);
            }

            if (company != null)
            {
                if (company.Connected)
                    company.Disconnect();

                Marshal.ReleaseComObject(company);
            }
        }
    }
}