using EXE_INTEGRACION.Models;
using EXE_INTEGRACION.Repositories;
using EXE_INTEGRACION.Sap;
using SAPbobsCOM;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace EXE_INTEGRACION.Processors
{
    public class DocumentCancellationProcessor
    {
        private readonly RMSCancelledDocumentRepository _repository;
        private readonly RMSCancellationLogRepository _logRepository;
        private Company _company;

        public DocumentCancellationProcessor(RMSCancelledDocumentRepository repository, RMSCancellationLogRepository logRepository)
        {
            _repository = repository;
            _logRepository = logRepository;
        }


        /// Consulta documentos anulados en RMS y los procesa en SAP.
        public void ProcesarDocumentosAnulados()
        {
            try
            {
                DateTime fechaDesde = DateTime.Parse(ConfigurationManager.AppSettings["Rms.DateFrom"]);
                DateTime fechaHasta = DateTime.Parse(ConfigurationManager.AppSettings["Rms.DateTo"]);

                // 1. Obtener documentos anulados desde RMS.
                List<RMSCancelledDocumentData> documentos = _repository.ObtenerDocumentosAnulados(fechaDesde, fechaHasta);

                if (documentos == null || documentos.Count == 0)
                    return;

                // 2. Conectar a SAP una sola vez para todo el lote.
                Connect();

                if (_company == null || !_company.Connected)
                    throw new Exception("No se pudo establecer conexión con SAP.");

                // 3. Crear cliente SAP con la misma instancia Company.
                var sapClient = new SapDocumentCancellationClient(_company);

                // 4. Procesar cada documento.
                foreach (var documento in documentos)
                {
                    try
                    {
                        ProcesarAnulacion(documento, sapClient);
                    }
                    catch (Exception ex)
                    {
                        // El error de un documento no debe detener el lote.
                        // ProcesarAnulacion registra el resultado individual.
                        System.Diagnostics.Debug.WriteLine($"Error anulando RMS {documento.Validatx}: {ex.Message}");
                    }
                }
            }
            finally
            {
                // 5. Cerrar conexión al finalizar todo el lote.
                Disconnect();
            }
        }
        /// Procesa la anulación de una Boleta o Factura y sus pagos.
        private void ProcesarAnulacion(RMSCancelledDocumentData documento, SapDocumentCancellationClient sapClient)
        {
            int idLog = 0;
            int docEntry = 0;
            int docNum = 0;

            string estado = "ERROR";
            string mensaje = string.Empty;

            bool transaccionIniciada = false;

            try
            {
                string validatx = documento.Validatx;

                // 1. Registrar inicio.
                idLog = _logRepository.RegistrarResultadoAnulacion(
                    new RMSCancellationLogData
                    {
                        StoreNo = documento.StoreNo,
                        ReceiptId = documento.ReceiptId,
                        Validatx = validatx,
                        FechaDocumento = documento.SalesDate,
                        Estado = "PROCESANDO",
                        Mensaje = "Iniciando proceso de anulación."
                    });

                // 2. Iniciar transacción SAP.
                _company.StartTransaction();
                transaccionIniciada = true;

                // 3. Buscar documento en SAP.
                var factura = sapClient.BuscarFactura(validatx);

                if (factura == null)
                    throw new Exception($"No se encontró documento SAP para {validatx}.");

                docEntry = factura.DocEntry;
                docNum = factura.DocNum;

                if (factura.Cancelled)
                    throw new Exception($"El documento SAP {docNum} ya se encuentra anulado.");

                // 4. Obtener pagos asociados.
                var pagos = sapClient.ObtenerPagosAsociados(docEntry);

                // 5. Anular pagos.
                foreach (var pago in pagos)
                {
                    sapClient.AnularPago(pago.DocEntry);
                    _logRepository.RegistrarResultadoAnulacionPago(idLog, pago.DocEntry, pago.DocNum, "OK", "Pago anulado correctamente.");
                }

                // 6. Anular factura o boleta.
                sapClient.AnularFactura(docEntry, documento.SalesDate);

                // 7. Confirmar transacción.
                if (_company.InTransaction)
                {
                    _company.EndTransaction(BoWfTransOpt.wf_Commit);
                    transaccionIniciada = false;
                }

                estado = "OK";
                mensaje = "Documento y pagos anulados correctamente.";
            }
            catch (Exception ex)
            {
                mensaje = ex.Message;

                if (transaccionIniciada && _company != null && _company.Connected && _company.InTransaction)
                {
                    try
                    {
                        _company.EndTransaction(BoWfTransOpt.wf_RollBack);
                        transaccionIniciada = false;
                    }
                    catch (Exception exRollback)
                    {
                        mensaje += " | Error Rollback: " + exRollback.Message;
                    }
                }
            }

            // 8. Registrar resultado final en RMS.
            try
            {
                _logRepository.RegistrarResultadoAnulacion(
                    new RMSCancellationLogData
                    {
                        StoreNo = documento.StoreNo,
                        ReceiptId = documento.ReceiptId,
                        Validatx = documento.Validatx,
                        DocEntry = docEntry > 0 ? docEntry : (int?)null,
                        DocNum = docNum > 0 ? docNum : (int?)null,
                        FechaDocumento = documento.SalesDate,
                        Estado = estado,
                        Mensaje = mensaje
                    });
            }
            catch (Exception exLog)
            {
                throw new Exception($"No se pudo registrar el resultado de anulación en RMS: {exLog.Message}", exLog);
            }

            if (estado == "ERROR")
                throw new Exception(mensaje);
        }
        public void Connect()
        {
            if (_company != null && _company.Connected)
                return;

            _company = new Company();
            _company.Server = ConfigurationManager.AppSettings["Sap.Server"];
            _company.CompanyDB = ConfigurationManager.AppSettings["Sap.CompanyDB"];
            _company.UserName = ConfigurationManager.AppSettings["Sap.UserName"];
            _company.Password = ConfigurationManager.AppSettings["Sap.Password"];
            _company.DbUserName = ConfigurationManager.AppSettings["Sap.DbUserName"];
            _company.DbPassword = ConfigurationManager.AppSettings["Sap.DbPassword"];
            _company.LicenseServer = ConfigurationManager.AppSettings["Sap.LicenseServer"];
            _company.DbServerType = BoDataServerTypes.dst_HANADB;
            _company.language = BoSuppLangs.ln_Spanish;

            int result = _company.Connect();

            if (result != 0)
            {
                _company.GetLastError(out int errorCode, out string errorMessage);
                Marshal.ReleaseComObject(_company);
                _company = null;
                throw new Exception("Error conectando a SAP: " + errorCode + " - " + errorMessage);
            }
        }
        private void Disconnect()
        {
            if (_company == null)
                return;

            try
            {
                if (_company.Connected)
                    _company.Disconnect();
            }
            finally
            {
                System.Runtime.InteropServices.Marshal.ReleaseComObject(_company);
                _company = null;
            }
        }
        public class SapInvoiceInfo
        {
            public int DocEntry { get; set; }
            public int DocNum { get; set; }
            public DateTime DocDate { get; set; }
            public bool Cancelled { get; set; }
        }






    }
}
