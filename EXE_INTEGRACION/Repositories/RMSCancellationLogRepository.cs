using EXE_INTEGRACION.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXE_INTEGRACION.Repositories
{
    public class RMSCancellationLogRepository
    {
        private readonly string _connectionString;

        public RMSCancellationLogRepository()
        {
            _connectionString = ConfigurationManager.AppSettings["Rms.ConnectionString"];

        }


        /// Registra o actualiza el resultado de la anulación.
        /// Retorna el IdLog correspondiente.    
        public int RegistrarResultadoAnulacion(RMSCancellationLogData log)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand("SP_RMS_RegistrarResultadoAnulacion", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@StoreNo", SqlDbType.VarChar, 20).Value = log.StoreNo;
                command.Parameters.Add("@ReceiptId", SqlDbType.VarChar).Value = log.ReceiptId;
                command.Parameters.Add("@Validatx", SqlDbType.VarChar, 100).Value = (object)log.Validatx ?? DBNull.Value;
                command.Parameters.Add("@DocEntry", SqlDbType.Int).Value = (object)log.DocEntry ?? DBNull.Value;
                command.Parameters.Add("@DocNum", SqlDbType.Int).Value = (object)log.DocNum ?? DBNull.Value;
                command.Parameters.Add("@FechaDocumento", SqlDbType.DateTime).Value = (object)log.FechaDocumento ?? DBNull.Value;
                command.Parameters.Add("@Estado", SqlDbType.VarChar, 20).Value = log.Estado;
                command.Parameters.Add("@Mensaje", SqlDbType.VarChar, -1).Value = (object)log.Mensaje ?? DBNull.Value;

                connection.Open();

                object resultado = command.ExecuteScalar();

                if (resultado == null || resultado == DBNull.Value)
                    throw new Exception("No se pudo obtener el IdLog de la anulación.");

                return Convert.ToInt32(resultado);
            }
        }


        /// Registra o actualiza el resultado de la anulación de un pago.
        public void RegistrarResultadoAnulacionPago(int idLog, int docEntryPago, int? docNumPago, string estado, string mensaje)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand("SP_RMS_RegistrarResultadoAnulacionPago", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@IdLog", SqlDbType.Int).Value = idLog;
                command.Parameters.Add("@DocEntryPago", SqlDbType.Int).Value = docEntryPago;
                command.Parameters.Add("@DocNumPago", SqlDbType.Int).Value = (object)docNumPago ?? DBNull.Value;
                command.Parameters.Add("@Estado", SqlDbType.VarChar, 20).Value = estado;
                command.Parameters.Add("@Mensaje", SqlDbType.VarChar, -1).Value = (object)mensaje ?? DBNull.Value;

                connection.Open();

                command.ExecuteNonQuery();
            }
        }
    }
}
