using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXE_INTEGRACION.Models
{
    public class RMSCancellationLogData
    {
        public int IdLog { get; set; }
        public string StoreNo { get; set; }
        public string ReceiptId { get; set; }
        public string Validatx { get; set; }

        public int? DocEntry { get; set; }
        public int? DocNum { get; set; }

        public DateTime? FechaDocumento { get; set; }
        public string Estado { get; set; }
        public string Mensaje { get; set; }
    }
}
