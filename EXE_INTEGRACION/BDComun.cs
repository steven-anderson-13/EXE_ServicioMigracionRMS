using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXE_INTEGRACION
{
    class BDComun
    {
        public static SqlConnection ObtnerConexion(string GMI_BD)
        {
            if (GMI_BD.Equals("RETAILDATA-21-10-26"))
            {
                SqlConnection Conn = new SqlConnection("Data source=WIN-1D26T1V54HR; Initial Catalog=RETAILDATA_PRUEBA; User Id=almacen2; Password=12345a.;MultipleActiveResultSets = true;Connection Timeout =0");
                Conn.Open();
                return Conn;
            }
            else
            {
                SqlConnection Conn = new SqlConnection("Data source=192.168.1.2; Initial Catalog=SBO_RumiImport; User Id=sa; Password=B1Admin;MultipleActiveResultSets = true;Connection Timeout =0");
                Conn.Open();
                return Conn;
            }
        }
    }
}
