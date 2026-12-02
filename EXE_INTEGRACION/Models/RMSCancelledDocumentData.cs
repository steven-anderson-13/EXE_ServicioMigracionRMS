using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXE_INTEGRACION.Models
{
    public class RMSCancelledDocumentData
    {
        public string StoreNo { get; set; }
        public string ReceiptId { get; set; }

        public string DocNumber { get; set; }
        public string StoreName { get; set; }

        public string DocNumberErp { get; set; }
        public string DocEntryErp { get; set; }
        public string sMessage { get; set; }

        public DateTime SalesDate { get; set; }
        public string StatusCode { get; set; }

        public string Validatx => $"{StoreNo}@{ReceiptId}";
    }
}
