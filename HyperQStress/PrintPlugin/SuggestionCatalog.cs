using System;
using System.Collections.Generic;
using System.Data.SQLite;

namespace PrintPlugin
{
    /// <summary>
    /// The suggestions of the 显示建议>> list, which the operator ticks into the final
    /// conclusion: the table suggestion(ID, TYPE, DESCRIPTION, TEST_TYPE, SORT_ORDER) in the
    /// launcher's user.db (LauncherDatabase), TEST_TYPE being STRESS or REST, edited in the
    /// launcher's 设置 → 建议管理. It replaces Templates\Sdiagnosis.xlsx / Rdiagnosis.xlsx; the
    /// form still reads that file when there is no database or no table, so an analyzer
    /// installed without the launcher keeps its list. Read each time the list is opened, so an
    /// edit shows at the next 显示建议>>. The same file is in both print plugins.
    /// </summary>
    internal static class SuggestionCatalog
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(SuggestionCatalog));

        public const string STRESS = "STRESS";
        public const string REST = "REST";

        /// <summary>
        /// The TYPE of the STRESS rows that are the Sprint_WH form's 1、ECG运动负荷试验检测结论
        /// list (its 显示结论), not suggestions: every other list leaves them out. The launcher
        /// offers this type in 建议管理 and adds a starter list once (2026-11-15).
        /// </summary>
        public const string ECG_CONCLUSION_TYPE = "ECG结论";

        internal sealed class Suggestion
        {
            public string Type;
            public string Description;
        }

        /// <summary>
        /// The suggestions of that test type in their SORT_ORDER, or null when there is no
        /// database, no table or it cannot be read - the caller then falls back to the Excel file.
        /// </summary>
        public static List<Suggestion> Load(string testType)
        {
            string databaseFile = LauncherDatabase.Find();
            if (databaseFile == null)
            {
                return null;
            }
            try
            {
                using (SQLiteConnection connection = LauncherDatabase.OpenReadOnly(databaseFile))
                {
                    if (!LauncherDatabase.HasTable(connection, "suggestion"))
                    {
                        _log.Info("No suggestion table in " + databaseFile);
                        return null;
                    }
                    List<Suggestion> suggestions = new List<Suggestion>();
                    using (SQLiteCommand cmd = connection.CreateCommand())
                    {
                        cmd.CommandText = "SELECT TYPE, DESCRIPTION FROM suggestion WHERE TEST_TYPE = @testType ORDER BY SORT_ORDER, ID";
                        cmd.Parameters.AddWithValue("@testType", testType);
                        using (SQLiteDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string description = reader.IsDBNull(1) ? "" : reader.GetString(1).Trim();
                                if (description.Length > 0)
                                {
                                    suggestions.Add(new Suggestion
                                    {
                                        Type = reader.IsDBNull(0) ? "" : reader.GetString(0).Trim(),
                                        Description = description
                                    });
                                }
                            }
                        }
                    }
                    _log.Info(suggestions.Count + " " + testType + " suggestions read from " + databaseFile);
                    return suggestions;
                }
            }
            catch (Exception ex)
            {
                _log.Warn("Could not read the suggestions from " + databaseFile, ex);
                return null;
            }
        }
    }
}
