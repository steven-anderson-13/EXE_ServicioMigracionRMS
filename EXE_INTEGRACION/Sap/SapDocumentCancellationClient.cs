using SAPbobsCOM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace EXE_INTEGRACION.Sap
{
    public class SapDocumentCancellationClient 
    {
        private readonly Company _company;

        public SapDocumentCancellationClient(Company company)
        {
            _company = company ?? throw new ArgumentNullException(nameof(company));

            if (!_company.Connected)
                throw new Exception("La conexión SAP no está activa.");
        }
        public class SapInvoiceInfo
        {
            public int DocEntry { get; set; }
            public int DocNum { get; set; }
            public DateTime DocDate { get; set; }
            public bool Cancelled { get; set; }
        }
        public SapInvoiceInfo BuscarFactura(string validatx)
        {
            if (string.IsNullOrWhiteSpace(validatx))
                throw new ArgumentException("El código Validatx es obligatorio.", nameof(validatx));

            Documents factura = null;

            try
            {
                Recordset rs = (Recordset)_company.GetBusinessObject(BoObjectTypes.BoRecordset);

                try
                {
                    string codigo = validatx.Replace("'", "''");

                    rs.DoQuery($@"
                    SELECT 
                    ""DocEntry"",
                    ""DocNum"",
                    ""DocDate"",
                    ""CANCELED""
                    FROM OINV
                    WHERE ""U_RMS_VALIDATX"" = '{codigo}' ");

                    if (rs.EoF)
                        return null;

                    int docEntry = Convert.ToInt32(rs.Fields.Item("DocEntry").Value);

                    factura = (Documents)_company.GetBusinessObject(BoObjectTypes.oInvoices);

                    if (!factura.GetByKey(docEntry))
                    {
                        LiberarObjeto(factura);
                        return null;
                    }

                    //return factura;
                    // Si encontramos el documento:
                    return new SapInvoiceInfo
                    {
                        DocEntry = Convert.ToInt32(rs.Fields.Item("DocEntry").Value),
                        DocNum = Convert.ToInt32(rs.Fields.Item("DocNum").Value),
                        DocDate = Convert.ToDateTime(rs.Fields.Item("DocDate").Value),
                        Cancelled = Convert.ToString(rs.Fields.Item("CANCELED").Value) == "Y"
                    };
                }
                finally
                {
                    LiberarObjeto(rs);
                }
            }
            catch (Exception ex)
            {
                if (factura != null)
                    LiberarObjeto(factura);

                throw new Exception($"Error al buscar la factura en SAP. Validatx: {validatx}. Detalle: {ex.Message}", ex);
            }
        }
        public List<(int DocEntry, int DocNum)> ObtenerPagosAsociados(int docEntryFactura)
        {
            var pagos = new List<(int DocEntry, int DocNum)>();

            Recordset rs = null;

            try
            {
                rs = (Recordset)_company.GetBusinessObject(BoObjectTypes.BoRecordset);

                rs.DoQuery($@"
                SELECT DISTINCT
                    T0.""DocEntry"",
                    T0.""DocNum""
                FROM ORCT T0
                INNER JOIN RCT2 T1
                    ON T1.""DocNum"" = T0.""DocEntry""
                WHERE
                    T1.""InvType"" = 13
                    AND T1.""DocEntry"" = {docEntryFactura}
                    AND T0.""Canceled"" = 'N'
                ORDER BY T0.""DocEntry""
            ");

                while (!rs.EoF)
                {
                    pagos.Add((
                        Convert.ToInt32(rs.Fields.Item("DocEntry").Value),
                        Convert.ToInt32(rs.Fields.Item("DocNum").Value)
                    ));

                    rs.MoveNext();
                }

                return pagos;
            }
            finally
            {
                LiberarObjeto(rs);
            }
        }
        public void AnularPago(int docEntryPago)
        {
            Payments pago = null;

            try
            {
                pago = (Payments)_company.GetBusinessObject(BoObjectTypes.oIncomingPayments);

                if (!pago.GetByKey(docEntryPago))
                    throw new Exception($"No se encontró el pago recibido DocEntry {docEntryPago}.");

                if (pago.Cancelled == BoYesNoEnum.tYES)
                    return;

                int resultado = pago.Cancel();

                if (resultado != 0)
                {
                    _company.GetLastError(out int codigo, out string mensaje);

                    throw new Exception($"Error anulando pago {docEntryPago}. SAP {codigo}: {mensaje}");
                }
            }
            finally
            {
                LiberarObjeto(pago);
            }
        }
        public void AnularFactura(int docEntry, DateTime fechaDocumento)
        {
            Documents factura = null;
            Documents cancelacion = null;

            try
            {
                factura = (Documents)_company.GetBusinessObject(BoObjectTypes.oInvoices);

                if (!factura.GetByKey(docEntry))
                    throw new Exception($"No se encontró la factura DocEntry {docEntry}.");

                if (factura.Cancelled == BoYesNoEnum.tYES)
                    return;

                //cancelacion = factura.CreateCancellationDocument();
                try
                {
                    cancelacion = factura.CreateCancellationDocument();
                }
                catch (Exception ex)
                {
                    _company.GetLastError(
                        out int codigoSAP,
                        out string mensajeSAP);

                    throw new Exception(
                        $"Error al ejecutar CreateCancellationDocument(). " +
                        $"DocEntry: {docEntry}. " +
                        $"Error COM: {ex.Message}. " +
                        $"Código SAP: {codigoSAP}. " +
                        $"Mensaje SAP: {mensajeSAP}",
                        ex);
                }

                if (cancelacion == null)
                    throw new Exception($"No fue posible crear el documento de cancelación de {docEntry}.");

                cancelacion.DocDate = fechaDocumento;
                cancelacion.TaxDate = fechaDocumento;

                int resultado = cancelacion.Add();

                if (resultado != 0)
                {
                    _company.GetLastError(out int codigo, out string mensaje);

                    throw new Exception(
                        $"Error anulando factura {docEntry}. SAP {codigo}: {mensaje}");
                }
            }
            finally
            {
                LiberarObjeto(cancelacion);
                LiberarObjeto(factura);
            }
        }
        private void LiberarObjeto(object objeto)
        {
            if (objeto != null && Marshal.IsComObject(objeto))
                Marshal.ReleaseComObject(objeto);
        }

    }
}
