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
    public class RMSCancelledDocumentRepository
    {
        private readonly string _connectionString;
        public RMSCancelledDocumentRepository()
        {
            _connectionString = ConfigurationManager.AppSettings["Rms.ConnectionString"];
        }

        public List<RMSCancelledDocumentData> ObtenerDocumentosAnulados(DateTime fechaDesde, DateTime fechaHasta)
        {
            var documentos = new List<RMSCancelledDocumentData>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand("SP_RMS_ObtenerDocumentosAnulados", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@FechaDesde", SqlDbType.DateTime).Value = fechaDesde;
                command.Parameters.Add("@FechaHasta", SqlDbType.DateTime).Value = fechaHasta;

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        documentos.Add(new RMSCancelledDocumentData
                        {
                            StoreNo = reader["StoreNo"].ToString(),
                            ReceiptId = reader["ReceiptId"].ToString(),
                            DocNumber = reader["DocNumber"].ToString(),
                            StoreName = reader["StoreName"].ToString(),
                            DocNumberErp = reader["DocNumberErp"].ToString(),
                            DocEntryErp = reader["DocEntryErp"].ToString(),
                            sMessage = reader["sMessage"].ToString(),
                            SalesDate = Convert.ToDateTime(reader["SalesDate"]),
                            StatusCode = reader["StatusCode"].ToString()
                        });
                    }
                }

                //connection.Close();
            }

            return documentos;
        }

        public int RegistrarResultadoAnulacion(RMSCancellationLogData log)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand("SP_RMS_RegistrarResultadoAnulacion", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@StoreNo", SqlDbType.VarChar, 20).Value = log.StoreNo;
                command.Parameters.Add("@ReceiptId", SqlDbType.BigInt).Value = log.ReceiptId;
                command.Parameters.Add("@Validatx", SqlDbType.VarChar, 100).Value = log.Validatx;
                command.Parameters.Add("@DocEntry", SqlDbType.Int).Value = (object)log.DocEntry ?? DBNull.Value;
                command.Parameters.Add("@DocNum", SqlDbType.Int).Value = (object)log.DocNum ?? DBNull.Value;
                command.Parameters.Add("@FechaDocumento", SqlDbType.DateTime).Value = (object)log.FechaDocumento ?? DBNull.Value;
                command.Parameters.Add("@Estado", SqlDbType.VarChar, 20).Value = log.Estado;
                command.Parameters.Add("@Mensaje", SqlDbType.VarChar, -1).Value = (object)log.Mensaje ?? DBNull.Value;

                connection.Open();

                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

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
                connection.Close();
            }
        }
    }
}
