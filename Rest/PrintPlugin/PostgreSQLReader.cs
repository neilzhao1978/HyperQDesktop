using System;
using System.Data;
using License;
using Npgsql;

namespace PgReader
{
    public class PostgreSQLReader
    {
        // Connection string is stored AES-encrypted (License.StringCipher, "printplugin") so the
        // database password is not exposed in a decompiled assembly. Decrypted once at construction.
        private const string _connectionCipher = "leuRsZVj1GTmcagqcTQNzLNTLTz5Q53+XFzUmtCGbCEEJv/pahbJWZsTg4ijc3rgpbIKJYg9OpnW/7jYVfSTFUCjxUdsGT1y+QS6FAxfGkAILjDbJcQ1BvdKo/HHwZVfyEI5mgXyML8chJbUJUUWgSx8zX66jvVvpBzmyv91CKi01v3Cl9dvQeMz477EuV24O/xX7p3afSITF8/bhGzQkw==";

        private readonly string _connectionString = StringCipher.Decrypt(_connectionCipher, "printplugin");

        /// <summary>
        /// Initializes the reader with a PostgreSQL connection string.
        /// </summary>
        public PostgreSQLReader()
        {
        }

        /// <summary>
        /// Retrieves the diag_result for the latest exam of a given patient name.
        /// If multiple exams exist, the one with the latest exam_date_time is returned.
        /// </summary>
        /// <param name="patientName">The name of the patient.</param>
        /// <returns>
        /// The diag_result of the latest exam, null if no record is found,
        /// or empty string if the database is unavailable / cannot be queried.
        /// </returns>
        public string GetLatestDiagResultByPatientName(string patientName)
        {
            if (string.IsNullOrWhiteSpace(patientName))
                throw new ArgumentException("Patient name must not be null or empty.", nameof(patientName));

            string diagResult = null;

            try
            {
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open(); // may throw if DB is unreachable

                    string query = @"
                        SELECT em.diag_result
                        FROM exam_master em
                        JOIN patient_info pi ON em.patient_id = pi.patient_id
                        WHERE pi.patient_name = @patientName AND em.exam_class = '1'
                        ORDER BY em.exam_date_time DESC
                        LIMIT 1;";

                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@patientName", patientName);

                        using (var reader = command.ExecuteReader()) // may also throw on DB issues
                        {
                            if (reader.Read() && !reader.IsDBNull(0))
                            {
                                diagResult = reader.GetString(0);
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Here you could log the exception if you have a logger.
                // For connectivity or other DB-related problems, return empty string.
                return string.Empty;
            }

            return diagResult;
        }
    }
}