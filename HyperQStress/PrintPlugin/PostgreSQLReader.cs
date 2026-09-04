using System;
using System.Data;
using License;
using Npgsql;

namespace PgReader
{
    public class PostgreSQLReader
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(PostgreSQLReader));

        // Connection string is stored AES-encrypted (License.StringCipher, "printplugin") so the
        // database password is not exposed in a decompiled assembly. Decrypted once at construction.
        private const string _connectionCipher = "leuRsZVj1GTmcagqcTQNzLNTLTz5Q53+XFzUmtCGbCEEJv/pahbJWZsTg4ijc3rgpbIKJYg9OpnW/7jYVfSTFUCjxUdsGT1y+QS6FAxfGkAILjDbJcQ1BvdKo/HHwZVfyEI5mgXyML8chJbUJUUWgSx8zX66jvVvpBzmyv91CKi01v3Cl9dvQeMz477EuV24O/xX7p3afSITF8/bhGzQkw==";

        private readonly string _connectionString = StringCipher.Decrypt(_connectionCipher, "printplugin");

        public PostgreSQLReader()
        {
        }

        public string GetLatestDiagResultByPatientName(string patientName)
        {
            if (string.IsNullOrWhiteSpace(patientName))
                throw new ArgumentException("Patient name must not be null or empty.", nameof(patientName));

            string diagResult = null;
            try
            {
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
            }
            catch (Exception ex)
            {
                _log.Error($"Failed to read latest diag result for patient '{patientName}' from PostgreSQL", ex);
                diagResult = string.Empty;
            }



            return diagResult;
        }

        /// <summary>
        /// Retrieves the Exercise ECG stress parameters for the latest exam and returns a readable sentence in Chinese.
        /// </summary>
        /// <param name="patientName">The name of the patient.</param>
        /// <returns>A formatted sentence containing ST Max/Min/Change, METs, and Duke score.</returns>
        public string GetLatestExerciseEcgResultByPatientName(string patientName)
        {
            if (string.IsNullOrWhiteSpace(patientName))
                throw new ArgumentException("Patient name must not be null or empty.", nameof(patientName));

            string resultSentence = "未找到该患者的运动心电图记录。"; // Updated default message to Chinese

            try
            {
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();

                    // Selecting the columns visible in the image.
                    string query = @"
                    SELECT 
                        em.stress_st_max, 
                        em.stress_st_max_time, 
                        em.stress_st_min, 
                        em.stress_st_min_time, 
                        em.stress_st_change, 
                        em.stress_st_change_time, 
                        em.stress_mets_max, 
                        em.stress_duke
                    FROM exam_master em
                    JOIN patient_info pi ON em.patient_id = pi.patient_id
                    WHERE pi.patient_name = @patientName and em.exam_class='2'
                    ORDER BY em.exam_date_time DESC
                    LIMIT 1;";

                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@patientName", patientName);

                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Helper function to safely get string or return "N/A" if null
                                string GetVal(int index) => reader.IsDBNull(index) ? "N/A" : reader.GetString(index);

                                var stMax = GetVal(0);
                                var stMaxTime = GetVal(1);
                                var stMin = GetVal(2);
                                var stMinTime = GetVal(3);
                                var stChange = GetVal(4);
                                var stChangeTime = GetVal(5);
                                var metsMax = GetVal(6);
                                var duke = GetVal(7);

                                // Construct the readable sentence in Chinese
                                resultSentence = $"运动心电图相关数据：最高ST段为 {stMax}，出现在时间点 {stMaxTime}；" +
                                                 $"最低ST段为 {stMin}，出现在时间点 {stMinTime}；" +
                                                 $"ST段改变为 {stChange}，出现在时间点 {stChangeTime}。" +
                                                 $"此外，达到的最大代谢当量（METs）为 {metsMax}，" +
                                                 $"杜克评分（Duke Score）为 {duke}。";
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                _log.Error($"Failed to read latest exercise ECG result for patient '{patientName}' from PostgreSQL", ex);
                resultSentence = string.Empty;
            }


            return resultSentence;
        }
    }
}