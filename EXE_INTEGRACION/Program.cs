using EXE_INTEGRACION.Data;
using EXE_INTEGRACION.Processors;
using EXE_INTEGRACION.Repositories;
using EXE_INTEGRACION.Sap;
using EXE_INTEGRACION.Services;
using log4net;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXE_INTEGRACION
{
    class Program
    {
        //private static readonly ILog Log = LogManager.GetLogger(typeof(Program));
        private static SAPbobsCOM.Company _company;
        static void Main(string[] args)
        {
            //log4net.Config.XmlConfigurator.Configure(); // lee App.config
            //Log.Info("ServicioIntegracion iniciado.");
            try
            {
                ////--------- MIGRAR ORDENES DE COMPRA SOL --------//
                //using (var sap = new SapDiApiClient())
                //{
                //    var repository = new RmsRepository();
                //    var processor = new IntegrationProcessor(repository, sap);
                //    processor.RunOC();
                //}

                ////--------- MIGRAR ORDENES DE COMPRA USD --------// CON ALERTA CONTAB
                //using (var sap = new SapDiApiClient())
                //{
                //    var repository = new RmsRepository();
                //    var processor = new IntegrationProcessor(repository, sap);
                //    processor.RunOC_ME();
                //}

                ////--------- MIGRAR ENTRADA DE MERCACIAS POR COMPRA SOL --------//
                //using (var sapVoucher = new SapGoodsReceiptClient())
                //{
                //    var repositoryVoucher = new RmsVoucherRepository();
                //    var procesorVoucher = new VoucherIntegrationProcessor(repositoryVoucher, sapVoucher);
                //    procesorVoucher.RunEM();
                //}


                ////--------- REGISTRAR ENTRADAS DE MERCANCIAS POR FACTURA RESERVA IMPORTACIONES --------//   CON ALERTA CONTAB
                //using (var client = new SapGoodsReceiptReserveInvoiceClient())
                //{
                //    var repository = new SapGoodsReceiptReserveInvoiceRepository();
                //    var log = new GoodsReceiptReserveInvoiceLogRepository();
                //    var rmsVoucherRepository = new RmsVoucherRepository();
                //    var processor = new GoodsReceiptReserveInvoiceIntegrationProcessor(repository, client, log, rmsVoucherRepository);
                //    processor.Run_EntradaMercancia_FR();
                //}

                ////--------- REGISTRAR TRANSFERENCIA DE STOCK POR ENTRADA MERCABCIA IMPORTACIONES --------//
                //using (var sapTransf = new SapStockTransferClient())
                //{
                //    var sapRepository = new SapStockTransferRepository();
                //    var logRepository = new StockTransferLogRepository();
                //    var processor = new StockTransferIntegrationProcessor(sapRepository, sapTransf, logRepository);
                //    processor.RunImportTransfers();
                //}

                ////--------- MIGRAR FACTURA DE ANTICIPO --------//
                //using (var sapBusinessPartner = new SapBusinessPartnerClient())
                //{
                //    var repository = new RMSDownPaymentRepository();
                //    var logRepository = new RMSDownPaymentLogRepository();
                //    var processor = new DownPaymentIntegrationProcessor(repository, logRepository, sapBusinessPartner);
                //    processor.RunFacturasAnticipos();
                //}


                //--------- ANULAR DOCUMENTOS EN SAP --------//
                var repository_cancell = new RMSCancelledDocumentRepository();
                var logRepository_cancell = new RMSCancellationLogRepository();
                var processor_cancell = new DocumentCancellationProcessor(repository_cancell, logRepository_cancell);
                processor_cancell.ProcesarDocumentosAnulados();




                //Log.Info("ServicioIntegracion finalizado OK.");
            }
            catch (Exception ex)
            {
                //Log.Error("ServicioIntegracion fallo crítico en la ejecución principal.", ex);
            }
        }



    }
}
