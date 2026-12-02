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
    public class SapGoodsReceiptReserveInvoiceRepository
    {
        // ----------------------- CONEXION A ODBC -----------------------------
        public List<GoodsReceiptReserveInvoiceData> ObtenerFacturasReservaImportacion(DateTime fechaDesde, DateTime fechaHasta)
        {
            var lista = new List<GoodsReceiptReserveInvoiceData>();

            using (OdbcConnection conn = SAPCONN.GetConnection())
            {
                using (OdbcCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"CALL ""SBO_VIALE_PRODUCCION"".""SP_VIA_ObtenerFacturasReservaImportacion"" (?, ?)";

                    cmd.CommandType = CommandType.Text;

                    // Los parámetros ODBC se envían por posición.
                    cmd.Parameters.Add("FechaDesde", OdbcType.Date).Value = fechaDesde.Date;
                    cmd.Parameters.Add("FechaHasta", OdbcType.Date).Value = fechaHasta.Date;

                    using (OdbcDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new GoodsReceiptReserveInvoiceData
                            {
                                DocEntry = Convert.ToInt32(reader["DocEntry"]),
                                DocNum = Convert.ToInt32(reader["DocNum"]),
                                DocDate = Convert.ToDateTime(reader["TaxDate"]),
                                DocDueDate = Convert.ToDateTime(reader["DocDueDate"]),
                                CardCode = Convert.ToString(reader["CardCode"]),
                                CardName = Convert.ToString(reader["CardName"]),
                                DocCur = Convert.ToString(reader["DocCur"]),
                                DocTotal = Convert.ToDecimal(reader["DocTotal"]),
                                U_BPP_MDTD = Convert.ToString(reader["U_BPP_MDTD"]),
                                U_BPP_MDSD = Convert.ToString(reader["U_BPP_MDSD"]),
                                U_BPP_MDCD = Convert.ToString(reader["U_BPP_MDCD"]),
                                Comments = Convert.ToString(reader["Comments"]),
                                JournalMemo = Convert.ToString(reader["JrnlMemo"])
                            });
                        }
                    }
                }
            }

            return lista;
        }
                
        public List<GoodsReceiptReserveInvoiceLineData> ObtenerDetalleFacturaReservaImportacion(int docEntry)
        {
            var lista = new List<GoodsReceiptReserveInvoiceLineData>();
            using (OdbcConnection conn = SAPCONN.GetConnection())
            {
                using (OdbcCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"CALL ""SBO_VIALE_PRODUCCION"".""SP_VIA_ObtenerDetalleFacturaReservaImportacion"" (?)";
                    cmd.CommandType = CommandType.Text;

                    // Los parámetros ODBC se envían por posición.
                    cmd.Parameters.Add("docEntry", OdbcType.Int).Value = docEntry;
                    using (OdbcDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new GoodsReceiptReserveInvoiceLineData
                            {
                                DocEntry = Convert.ToInt32(reader["DocEntry"]),
                                LineNum = Convert.ToInt32(reader["LineNum"]),
                                ItemCode = Convert.ToString(reader["ItemCode"]),
                                Dscription = Convert.ToString(reader["Dscription"]),
                                Quantity = Convert.ToDecimal(reader["Quantity"]),
                                WhsCode = Convert.ToString(reader["WhsCode"]),
                                UomCode = Convert.ToString(reader["UomCode"]),
                                Price = Convert.ToDecimal(reader["Price"]),
                                Currency = Convert.ToString(reader["Currency"]),
                                TaxCode = Convert.ToString(reader["TaxCode"]),
                                DiscPrcnt = Convert.ToDecimal(reader["DiscPrcnt"]),
                                AcctCode = Convert.ToString(reader["AcctCode"]),
                                OcrCode = Convert.ToString(reader["OcrCode"]),
                                OcrCode2 = Convert.ToString(reader["OcrCode2"]),
                                OcrCode3 = Convert.ToString(reader["OcrCode3"]),
                                OcrCode4 = Convert.ToString(reader["OcrCode4"]),
                                OcrCode5 = Convert.ToString(reader["OcrCode5"])
                            });
                        }
                    }
                }
            }
            return lista;
        }

        //private Company _company;

        //public SapGoodsReceiptReserveInvoiceRepository(Company company)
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


        //public List<GoodsReceiptReserveInvoiceData> ObtenerFacturasReservaImportacion(DateTime fechaDesde, DateTime fechaHasta)
        //{
        //    var lista = new List<GoodsReceiptReserveInvoiceData>();

        //    Connect();

        //    Recordset rs = null;

        //    try
        //    {
        //        rs = (Recordset)_company.GetBusinessObject(BoObjectTypes.BoRecordset);
        //        string desde = fechaDesde.ToString("yyyy-MM-dd");
        //        string hasta = fechaHasta.ToString("yyyy-MM-dd");
        //        rs.DoQuery($@"CALL ""SP_VIA_ObtenerFacturasReservaImportacion"" ('{desde}', '{hasta}')");

        //        while (!rs.EoF)
        //        {
        //            lista.Add(new GoodsReceiptReserveInvoiceData
        //            {
        //                DocEntry = Convert.ToInt32(rs.Fields.Item("DocEntry").Value),
        //                DocNum = Convert.ToInt32(rs.Fields.Item("DocNum").Value),
        //                DocDate = Convert.ToDateTime(rs.Fields.Item("TaxDate").Value),
        //                DocDueDate = Convert.ToDateTime(rs.Fields.Item("DocDueDate").Value),
        //                CardCode = Convert.ToString(rs.Fields.Item("CardCode").Value),
        //                CardName = Convert.ToString(rs.Fields.Item("CardName").Value),
        //                DocCur = Convert.ToString(rs.Fields.Item("DocCur").Value),
        //                DocTotal = Convert.ToDecimal(rs.Fields.Item("DocTotal").Value),
        //                U_BPP_MDTD = Convert.ToString(rs.Fields.Item("U_BPP_MDTD").Value),
        //                U_BPP_MDSD = Convert.ToString(rs.Fields.Item("U_BPP_MDSD").Value),
        //                U_BPP_MDCD = Convert.ToString(rs.Fields.Item("U_BPP_MDCD").Value),
        //                Comments = Convert.ToString(rs.Fields.Item("Comments").Value),
        //                JournalMemo = Convert.ToString(rs.Fields.Item("JrnlMemo").Value)
        //            });

        //            rs.MoveNext();
        //        }
        //    }
        //    finally
        //    {
        //        if (rs != null)
        //            Marshal.ReleaseComObject(rs);
        //        if (_company != null)
        //        {
        //            if (_company.Connected)
        //                _company.Disconnect();

        //            Marshal.ReleaseComObject(_company);
        //            _company = null;
        //        }
        //    }

        //    return lista;
        //}


        // ----------------------------------------------------


        //public List<GoodsReceiptReserveInvoiceLineData> ObtenerDetalleFacturaReservaImportacion(int docEntry)
        //{
        //    var lista = new List<GoodsReceiptReserveInvoiceLineData>();

        //    Connect();

        //    Recordset rs = null;

        //    try
        //    {
        //        rs = (Recordset)_company.GetBusinessObject(BoObjectTypes.BoRecordset);

        //        rs.DoQuery($@"CALL ""SP_VIA_ObtenerDetalleFacturaReservaImportacion"" ({docEntry})");

        //        while (!rs.EoF)
        //        {
        //            lista.Add(new GoodsReceiptReserveInvoiceLineData
        //            {
        //                DocEntry = Convert.ToInt32(rs.Fields.Item("DocEntry").Value),
        //                LineNum = Convert.ToInt32(rs.Fields.Item("LineNum").Value),
        //                ItemCode = Convert.ToString(rs.Fields.Item("ItemCode").Value),
        //                Dscription = Convert.ToString(rs.Fields.Item("Dscription").Value),
        //                Quantity = Convert.ToDecimal(rs.Fields.Item("Quantity").Value),
        //                WhsCode = Convert.ToString(rs.Fields.Item("WhsCode").Value),
        //                UomCode = Convert.ToString(rs.Fields.Item("UomCode").Value),
        //                Price = Convert.ToDecimal(rs.Fields.Item("Price").Value),
        //                Currency = Convert.ToString(rs.Fields.Item("Currency").Value),
        //                TaxCode = Convert.ToString(rs.Fields.Item("TaxCode").Value),
        //                DiscPrcnt = Convert.ToDecimal(rs.Fields.Item("DiscPrcnt").Value),
        //                AcctCode = Convert.ToString(rs.Fields.Item("AcctCode").Value),
        //                OcrCode = Convert.ToString(rs.Fields.Item("OcrCode").Value),
        //                OcrCode2 = Convert.ToString(rs.Fields.Item("OcrCode2").Value),
        //                OcrCode3 = Convert.ToString(rs.Fields.Item("OcrCode3").Value),
        //                OcrCode4 = Convert.ToString(rs.Fields.Item("OcrCode4").Value),
        //                OcrCode5 = Convert.ToString(rs.Fields.Item("OcrCode5").Value)
        //            });

        //            rs.MoveNext();
        //        }
        //    }
        //    finally
        //    {
        //        if (rs != null)
        //            Marshal.ReleaseComObject(rs);

        //        if (_company != null)
        //        {
        //            if (_company.Connected)
        //                _company.Disconnect();

        //            Marshal.ReleaseComObject(_company);
        //            _company = null;
        //        }
        //    }

        //    return lista;
        //}


    }
}
