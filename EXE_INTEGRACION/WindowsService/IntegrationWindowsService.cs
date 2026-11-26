using EXE_INTEGRACION.Data;
using EXE_INTEGRACION.Sap;
using EXE_INTEGRACION.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXE_INTEGRACION.WindowsService
{
    //public class IntegrationWindowsService : ServiceBase
    //{
        //private Timer _timer;
        //private bool _running;

        //public IntegrationWindowsService()
        //{
        //    ServiceName = "RMS.SBO.Integration";
        //    CanStop = true;
        //    AutoLog = true;
        //}

        //protected override void OnStart(string[] args)
        //{
        //    int seconds = int.Parse(
        //        ConfigurationManager.AppSettings[
        //            "Service.PollIntervalSeconds"] ?? "300");

        //    _timer = new Timer(seconds * 1000);
        //    _timer.AutoReset = true;
        //    _timer.Elapsed += (s, e) => ExecuteCycle();
        //    _timer.Start();

        //    ExecuteCycle();
        //}

        //private void ExecuteCycle()
        //{
        //    if (_running)
        //        return;

        //    _running = true;

        //    try
        //    {
        //        using (var sap = new SapDiApiClient())
        //        {
        //            var repository = new RmsRepository();

        //            var processor = new IntegrationProcessor(repository, sap);
        //            processor.RunOnce();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        try
        //        {
        //            System.Diagnostics.EventLog.WriteEntry(
        //                ServiceName,
        //                ex.ToString(),
        //                System.Diagnostics.EventLogEntryType.Error);
        //        }
        //        catch
        //        {
        //            // Configurar un destino de logs alternativo.
        //        }
        //    }
        //    finally
        //    {
        //        _running = false;
        //    }
        //}

        //protected override void OnStop()
        //{
        //    if (_timer != null)
        //    {
        //        _timer.Stop();
        //        _timer.Dispose();
        //        _timer = null;
        //    }
        //}
    //}
}
