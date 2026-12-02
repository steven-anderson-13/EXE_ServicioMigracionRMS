using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXE_INTEGRACION.Models
{
    public class RMSCancellationPaymentLogData
    {
        public int IdLog { get; set; }
        public int DocEntryPago { get; set; }
        public int? DocNumPago { get; set; }

        public string Estado { get; set; }
        public string Mensaje { get; set; }
    }
}
