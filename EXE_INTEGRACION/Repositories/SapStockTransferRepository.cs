using EXE_INTEGRACION.Models;
using SAPbobsCOM;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Odbc;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace EXE_INTEGRACION.Repositories
{
    public class SapStockTransferRepository
    {
        // ----------------------- CONEXION A ODBC -----------------------------
        public List<StockTransferData> ObtenerEntradasImportacionCosteadas(DateTime fechaDesde, DateTime fechaHasta)
        {
            var resultado = new List<StockTransferData>();

            using (OdbcConnection conn = SAPCONN.GetConnection())
            {
                using (OdbcCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"CALL ""SBO_VIALE_PRODUCCION"".""SP_VIA_ObtenerEntradasImportacionCosteadas"" (?, ?)";

                    cmd.CommandType = CommandType.Text;

                    // Los parámetros ODBC se envían por posición.
                    cmd.Parameters.Add("FechaDesde", OdbcType.Date).Value = fechaDesde.Date;
                    cmd.Parameters.Add("FechaHasta", OdbcType.Date).Value = fechaHasta.Date;

                    using (OdbcDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            resultado.Add(new StockTransferData
                            {
                                DocEntry = Convert.ToInt32(reader["DocEntry"]),
                                DocNum = Convert.ToInt32(reader["DocNum"]),
                                DocDate = Convert.ToDateTime(reader["DocDate"]),
                                CardCode = Convert.ToString(reader["CardCode"]),
                                CardName = Convert.ToString(reader["CardName"]),
                                DocCur = Convert.ToString(reader["DocCur"]),
                                DocTotal = Convert.ToDecimal(reader["DocTotal"])
                            });
                        }
                    }
                }
            }

            return resultado;
        }
        public List<StockTransferLineData> ObtenerDetalleEntrada(int docEntry)
        {
            var resultado = new List<StockTransferLineData>();
            using (OdbcConnection conn = SAPCONN.GetConnection())
            {
                using (OdbcCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"CALL ""SBO_VIALE_PRODUCCION"".""SP_VIA_ObtenerDetalleEntradaImportacion"" (?)";
                    cmd.CommandType = CommandType.Text;

                    // Los parámetros ODBC se envían por posición.
                    cmd.Parameters.Add("docEntry", OdbcType.Int).Value = docEntry;
                    using (OdbcDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            resultado.Add(new StockTransferLineData
                            {
                                DocEntry = Convert.ToInt32(reader["DocEntry"]),
                                LineNum = Convert.ToInt32(reader["LineNum"]),
                                ItemCode = Convert.ToString(reader["ItemCode"]),
                                Dscription = Convert.ToString(reader["Dscription"]),
                                Quantity = Convert.ToDecimal(reader["Quantity"]),
                                WhsCode = Convert.ToString(reader["WhsCode"]),
                                UomCode = Convert.ToString(reader["UomCode"])
                            });
                        }
                    }
                }
            }
            return resultado;
        }

        //private Company _company;

        //public SapStockTransferRepository(Company company)
        //{
        //    _company = company;
        //}

        //public void Connect()
        //{
        //    if (_company != null && _company.Connected)
        //        return;

        //    _company = new Company();
        //    _company.Server = ConfigurationManager.AppSettings["Sap.Server"];
        //    _company.CompanyDB = ConfigurationManager.AppSettings["Sap.CompanyDB"];
        //    _company.UserName = ConfigurationManager.AppSettings["Sap.UserName"];
        //    _company.Password = ConfigurationManager.AppSettings["Sap.Password"];
        //    _company.DbUserName = ConfigurationManager.AppSettings["Sap.DbUserName"];
        //    _company.DbPassword = ConfigurationManager.AppSettings["Sap.DbPassword"];
        //    _company.LicenseServer = ConfigurationManager.AppSettings["Sap.LicenseServer"];
        //    _company.DbServerType = BoDataServerTypes.dst_HANADB;
        //    _company.language = BoSuppLangs.ln_Spanish;

        //    int result = _company.Connect();

        //    if (result != 0)
        //    {
        //        _company.GetLastError(out int errorCode, out string errorMessage);
        //        Marshal.ReleaseComObject(_company);
        //        _company = null;
        //        throw new Exception("Error conectando a SAP: " + errorCode + " - " + errorMessage);
        //    }
        //}


        //public List<StockTransferData> ObtenerEntradasImportacionCosteadas(DateTime fechaDesde, DateTime fechaHasta)
        //{
        //    var resultado = new List<StockTransferData>();

        //    Connect();

        //    Recordset rs = null;

        //    try
        //    {
        //        rs = (Recordset)_company.GetBusinessObject(BoObjectTypes.BoRecordset);
        //        string desde = fechaDesde.ToString("yyyy-MM-dd");
        //        string hasta = fechaHasta.ToString("yyyy-MM-dd");
        //        string query = $@"CALL ""SP_VIA_ObtenerEntradasImportacionCosteadas"" ('{desde}', '{hasta}')";

        //        rs.DoQuery(query);

        //        while (!rs.EoF)
        //        {
        //            resultado.Add(new StockTransferData
        //            {
        //                DocEntry = Convert.ToInt32(rs.Fields.Item("DocEntry").Value),
        //                DocNum = Convert.ToInt32(rs.Fields.Item("DocNum").Value),
        //                DocDate = Convert.ToDateTime(rs.Fields.Item("DocDate").Value),
        //                CardCode = Convert.ToString(rs.Fields.Item("CardCode").Value),
        //                CardName = Convert.ToString(rs.Fields.Item("CardName").Value),
        //                DocCur = Convert.ToString(rs.Fields.Item("DocCur").Value),
        //                DocTotal = Convert.ToDecimal(rs.Fields.Item("DocTotal").Value)
        //            });
        //            rs.MoveNext();
        //        }
        //    }
        //    finally
        //    {
        //        if (rs != null)
        //            System.Runtime.InteropServices.Marshal.ReleaseComObject(rs);

        //        if (_company != null)
        //        {
        //            if (_company.Connected)
        //                _company.Disconnect();

        //            Marshal.ReleaseComObject(_company);
        //            _company = null;
        //        }
        //    }

        //    return resultado;
        //}


        //public List<StockTransferLineData> ObtenerDetalleEntrada(int docEntry)
        //{
        //    var resultado = new List<StockTransferLineData>();

        //    Recordset rs = null;

        //    try
        //    {
        //        rs = (Recordset)_company.GetBusinessObject(BoObjectTypes.BoRecordset);

        //        rs.DoQuery($"CALL \"SP_VIA_ObtenerDetalleEntradaImportacion\"({docEntry})");

        //        while (!rs.EoF)
        //        {
        //            resultado.Add(new StockTransferLineData
        //            {
        //                DocEntry = Convert.ToInt32(rs.Fields.Item("DocEntry").Value),
        //                LineNum = Convert.ToInt32(rs.Fields.Item("LineNum").Value),
        //                ItemCode = Convert.ToString(rs.Fields.Item("ItemCode").Value),
        //                Dscription = Convert.ToString(rs.Fields.Item("Dscription").Value),
        //                Quantity = Convert.ToDecimal(rs.Fields.Item("Quantity").Value),
        //                WhsCode = Convert.ToString(rs.Fields.Item("WhsCode").Value),
        //                UomCode = Convert.ToString(rs.Fields.Item("UomCode").Value)
        //            });
        //            rs.MoveNext();
        //        }
        //    }
        //    finally
        //    {
        //        if (rs != null)
        //            System.Runtime.InteropServices.Marshal.ReleaseComObject(rs);

        //        if (_company != null)
        //        {
        //            if (_company.Connected)
        //                _company.Disconnect();

        //            Marshal.ReleaseComObject(_company);
        //            _company = null;
        //        }
        //    }

        //    return resultado;
        //}
    }
}
