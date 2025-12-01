using System;
using System.Data;
using Npgsql;

namespace PgReader
{
    public class PostgreSQLReader
    {
        private readonly string _connectionString = "Host=localhost;Port=5432;Username=postgres;Password=edanedan;Database=ENS";

        /// <summary>
        /// Initializes the reader with a PostgreSQL connection string.
        /// </summary>
        /// <param name="connectionString">Connection string to your PostgreSQL instance.</param>
        public PostgreSQLReader()
        {
        }

        /// <summary>
        /// Retrieves the diag_result for the latest exam of a given patient name.
        /// If multiple exams exist, the one with the latest exam_date_time is returned.
        /// </summary>
        /// <param name="patientName">The name of the patient.</param>
        /// <returns>The diag_result of the latest exam, or null if no record is found.</returns>
        public string GetLatestDiagResultByPatientName(string patientName)
        {
            if (string.IsNullOrWhiteSpace(patientName))
                throw new ArgumentException("Patient name must not be null or empty.", nameof(patientName));

            string diagResult = null; 

            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();

                string query = @"
                    SELECT em.diag_result
                    FROM exam_master em
                    JOIN patient_info pi ON em.patient_id = pi.patient_id
                    WHERE pi.patient_name = @patientName and em.exam_class='1'
                    ORDER BY em.exam_date_time DESC
                    LIMIT 1;";

                using (var command = new NpgsqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@patientName", patientName);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read() && !reader.IsDBNull(0))
                        {
                            diagResult = reader.GetString(0);
                        }
                    }
                }
            }

            return diagResult;
        }
    }
}