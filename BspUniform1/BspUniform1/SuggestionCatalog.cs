using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace BspUniform1
{
    /// <summary>
    /// The suggestions offered for the final conclusion in the analyzers' print windows
    /// (显示建议>>): the table suggestion(ID, TYPE, DESCRIPTION, TEST_TYPE, SORT_ORDER) in
    /// user.db, TEST_TYPE being STRESS or REST. It replaces the Excel files Templates\
    /// Sdiagnosis.xlsx / Rdiagnosis.xlsx the print plugins used to read. The launcher creates
    /// and edits it (设置 → 建议管理); the plugins only read it (PrintPlugin\SuggestionCatalog.cs),
    /// so its name and columns must not change. SORT_ORDER keeps the list in the order it is
    /// shown.
    /// </summary>
    internal static class SuggestionCatalog
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(SuggestionCatalog));

        public const string STRESS = "STRESS";
        public const string REST = "REST";
        // STRESS rows of this type are the Sprint_WH print form's ECG conclusions (its 1、 card's
        // 显示结论), not suggestions; the print plugins carry the same constant.
        public const string ECG_CONCLUSION_TYPE = "ECG结论";
        public const int MAX_TYPE_LENGTH = 20;
        public const int MAX_DESCRIPTION_LENGTH = 500;

        internal sealed class Suggestion
        {
            public long Id;
            public string Type;
            public string Description;
            public string TestType;
            public int SortOrder;
        }

        /// <summary>
        /// Creates the table when user.db has none and fills it, per test type, from the analyzer's
        /// own Excel file (so a site's edited list carries over), else from the list the product
        /// shipped with. Runs at startup after DbConn.EnsureUserTable; a failure is logged and
        /// only disables 建议管理.
        /// </summary>
        public static void EnsureTable(string databaseFile)
        {
            try
            {
                using (SQLiteConnection connection = Open(databaseFile))
                using (SQLiteCommand cmd = connection.CreateCommand())
                {
                    cmd.CommandText = "SELECT count(*) FROM sqlite_master WHERE type = 'table' AND name = 'suggestion'";
                    if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                    {
                        UpdateUneditedList(connection, cmd, STRESS, DefaultStress, FormerDefaultStress);
                        UpdateUneditedList(connection, cmd, REST, DefaultRest, Rest20261106, FormerDefaultRest);
                        AddEcgConclusionsOnce(connection, cmd);
                        return;
                    }
                    List<Suggestion> stress = Import(STRESS, "HyperQPath", Util.StressCalcEngine, "Sdiagnosis.xlsx", DefaultStress);
                    List<Suggestion> rest = Import(REST, "HyperQRestPath", Util.RestCalcEngine, "Rdiagnosis.xlsx", DefaultRest);
                    using (SQLiteTransaction transaction = connection.BeginTransaction())
                    {
                        cmd.Transaction = transaction;
                        cmd.CommandText = "CREATE TABLE suggestion(ID INTEGER PRIMARY KEY AUTOINCREMENT, " +
                            "TYPE TEXT NOT NULL DEFAULT '', DESCRIPTION TEXT NOT NULL, " +
                            "TEST_TYPE TEXT NOT NULL CHECK (TEST_TYPE IN ('STRESS', 'REST')), " +
                            "SORT_ORDER INTEGER NOT NULL DEFAULT 0)";
                        cmd.ExecuteNonQuery();
                        foreach (Suggestion suggestion in stress.Concat(rest))
                        {
                            Insert(cmd, suggestion);
                        }
                        transaction.Commit();
                    }
                    AddEcgConclusionsOnce(connection, cmd);
                }
            }
            catch (Exception ex)
            {
                _log.Error("Could not prepare the suggestion table in " + databaseFile, ex);
            }
        }

        // The Sprint_WH print form's 1、ECG运动负荷试验检测结论 has a 显示结论 list (2026-11-15): the
        // STRESS rows of type ECG结论. A starter list is added once, after the STRESS rows, and the
        // table catalog_seed(NAME) records that, so a site that deletes the rows does not get them
        // back. A site that already has ECG结论 rows gets none.
        private const string EcgConclusionSeed = "STRESS_ECG_CONCLUSION";

        private static void AddEcgConclusionsOnce(SQLiteConnection connection, SQLiteCommand cmd)
        {
            cmd.Transaction = null;
            cmd.Parameters.Clear();
            cmd.CommandText = "CREATE TABLE IF NOT EXISTS catalog_seed(NAME TEXT PRIMARY KEY)";
            cmd.ExecuteNonQuery();
            cmd.CommandText = "SELECT count(*) FROM catalog_seed WHERE NAME = @name";
            cmd.Parameters.AddWithValue("@name", EcgConclusionSeed);
            bool seeded = Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            cmd.Parameters.Clear();
            if (seeded)
            {
                return;
            }

            using (SQLiteTransaction transaction = connection.BeginTransaction())
            {
                cmd.Transaction = transaction;
                cmd.CommandText = "SELECT count(*) FROM suggestion WHERE TEST_TYPE = 'STRESS' AND TYPE = @type";
                cmd.Parameters.AddWithValue("@type", ECG_CONCLUSION_TYPE);
                bool present = Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                cmd.Parameters.Clear();
                int added = 0;
                if (!present)
                {
                    cmd.CommandText = "SELECT ifnull(max(SORT_ORDER), 0) FROM suggestion WHERE TEST_TYPE = 'STRESS'";
                    int order = Convert.ToInt32(cmd.ExecuteScalar());
                    foreach (string description in DefaultEcgConclusions)
                    {
                        Insert(cmd, new Suggestion { Type = ECG_CONCLUSION_TYPE, Description = description, TestType = STRESS, SortOrder = ++order });
                        cmd.Parameters.Clear();
                        added++;
                    }
                }
                cmd.CommandText = "INSERT INTO catalog_seed(NAME) VALUES (@name)";
                cmd.Parameters.AddWithValue("@name", EcgConclusionSeed);
                cmd.ExecuteNonQuery();
                cmd.Parameters.Clear();
                transaction.Commit();
                cmd.Transaction = null;
                _log.Info("Suggestion table: " + (present ? "ECG结论 rows already present, none added" : added + " ECG结论 rows added"));
            }
        }

        private static readonly string[] DefaultEcgConclusions =
        {
            "运动负荷试验阴性。",
            "运动负荷试验阳性。",
            "运动负荷试验可疑阳性。",
            "详情参见运动负荷检测报告相关页"
        };

        // Replaces a test type's suggestions (its ECG结论 rows aside) with the current shipped list
        // only when they are exactly one of the lists shipped before, in that order. Anything a
        // site has changed is its own list and stays. ECG结论 rows are kept, after the new list.
        private static void UpdateUneditedList(SQLiteConnection connection, SQLiteCommand cmd, string testType, string[,] defaults, params string[][,] formerLists)
        {
            cmd.Transaction = null;
            cmd.Parameters.Clear();
            var rows = new List<string[]>();
            cmd.CommandText = "SELECT TYPE, DESCRIPTION FROM suggestion WHERE TEST_TYPE = @testType AND TYPE <> @ecg ORDER BY SORT_ORDER, ID";
            cmd.Parameters.AddWithValue("@testType", testType);
            cmd.Parameters.AddWithValue("@ecg", ECG_CONCLUSION_TYPE);
            using (SQLiteDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    rows.Add(new[] { reader.IsDBNull(0) ? "" : reader.GetString(0), reader.GetString(1) });
                }
            }
            cmd.Parameters.Clear();
            if (!formerLists.Any(former => SameList(rows, former)))
            {
                return;
            }

            using (SQLiteTransaction transaction = connection.BeginTransaction())
            {
                cmd.Transaction = transaction;
                cmd.CommandText = "DELETE FROM suggestion WHERE TEST_TYPE = @testType AND TYPE <> @ecg";
                cmd.Parameters.AddWithValue("@testType", testType);
                cmd.Parameters.AddWithValue("@ecg", ECG_CONCLUSION_TYPE);
                cmd.ExecuteNonQuery();
                int count = defaults.GetLength(0);
                for (int i = 0; i < count; i++)
                {
                    Insert(cmd, new Suggestion { Type = defaults[i, 0], Description = defaults[i, 1], TestType = testType, SortOrder = i + 1 });
                }
                // The ECG结论 rows follow the list, in their own order.
                var ecgIds = new List<long>();
                cmd.Parameters.Clear();
                cmd.CommandText = "SELECT ID FROM suggestion WHERE TEST_TYPE = @testType AND TYPE = @ecg ORDER BY SORT_ORDER, ID";
                cmd.Parameters.AddWithValue("@testType", testType);
                cmd.Parameters.AddWithValue("@ecg", ECG_CONCLUSION_TYPE);
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ecgIds.Add(reader.GetInt64(0));
                    }
                }
                cmd.CommandText = "UPDATE suggestion SET SORT_ORDER = @order WHERE ID = @id";
                for (int i = 0; i < ecgIds.Count; i++)
                {
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@order", count + i + 1);
                    cmd.Parameters.AddWithValue("@id", ecgIds[i]);
                    cmd.ExecuteNonQuery();
                }
                cmd.Parameters.Clear();
                transaction.Commit();
                cmd.Transaction = null;
            }
            _log.Info("Suggestion table: the unedited former " + testType + " list was replaced by the current " + defaults.GetLength(0) + " suggestions");
        }

        private static bool SameList(List<string[]> rows, string[,] list)
        {
            if (rows.Count != list.GetLength(0))
            {
                return false;
            }
            for (int i = 0; i < rows.Count; i++)
            {
                if (rows[i][0] != list[i, 0] || rows[i][1] != list[i, 1])
                {
                    return false;
                }
            }
            return true;
        }

        public static List<Suggestion> Load(string databaseFile)
        {
            List<Suggestion> suggestions = new List<Suggestion>();
            using (SQLiteConnection connection = Open(databaseFile))
            using (SQLiteCommand cmd = connection.CreateCommand())
            {
                cmd.CommandText = "SELECT ID, TYPE, DESCRIPTION, TEST_TYPE, SORT_ORDER FROM suggestion ORDER BY TEST_TYPE, SORT_ORDER, ID";
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        suggestions.Add(new Suggestion
                        {
                            Id = reader.GetInt64(0),
                            Type = reader.IsDBNull(1) ? "" : reader.GetString(1),
                            Description = reader.GetString(2),
                            TestType = reader.GetString(3),
                            SortOrder = reader.GetInt32(4)
                        });
                    }
                }
            }
            return suggestions;
        }

        /// <summary>Adds (Id 0, at the end of its test type's list) or updates a suggestion, SORT_ORDER included.</summary>
        public static void Save(string databaseFile, Suggestion suggestion)
        {
            using (SQLiteConnection connection = Open(databaseFile))
            using (SQLiteCommand cmd = connection.CreateCommand())
            {
                if (suggestion.Id == 0)
                {
                    cmd.CommandText = "SELECT ifnull(max(SORT_ORDER), 0) + 1 FROM suggestion WHERE TEST_TYPE = @testType";
                    cmd.Parameters.AddWithValue("@testType", suggestion.TestType);
                    suggestion.SortOrder = Convert.ToInt32(cmd.ExecuteScalar());
                    Insert(cmd, suggestion);
                    suggestion.Id = connection.LastInsertRowId;
                    return;
                }
                cmd.CommandText = "UPDATE suggestion SET TYPE = @type, DESCRIPTION = @description, TEST_TYPE = @testType, SORT_ORDER = @order WHERE ID = @id";
                cmd.Parameters.AddWithValue("@type", suggestion.Type ?? "");
                cmd.Parameters.AddWithValue("@description", suggestion.Description);
                cmd.Parameters.AddWithValue("@testType", suggestion.TestType);
                cmd.Parameters.AddWithValue("@order", suggestion.SortOrder);
                cmd.Parameters.AddWithValue("@id", suggestion.Id);
                cmd.ExecuteNonQuery();
            }
        }

        public static void Delete(string databaseFile, long id)
        {
            using (SQLiteConnection connection = Open(databaseFile))
            using (SQLiteCommand cmd = connection.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM suggestion WHERE ID = @id";
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Swaps the SORT_ORDER of two suggestions (上移 / 下移).</summary>
        public static void Swap(string databaseFile, Suggestion first, Suggestion second)
        {
            using (SQLiteConnection connection = Open(databaseFile))
            using (SQLiteTransaction transaction = connection.BeginTransaction())
            using (SQLiteCommand cmd = connection.CreateCommand())
            {
                cmd.Transaction = transaction;
                cmd.CommandText = "UPDATE suggestion SET SORT_ORDER = @order WHERE ID = @id";
                cmd.Parameters.AddWithValue("@order", second.SortOrder);
                cmd.Parameters.AddWithValue("@id", first.Id);
                cmd.ExecuteNonQuery();
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@order", first.SortOrder);
                cmd.Parameters.AddWithValue("@id", second.Id);
                cmd.ExecuteNonQuery();
                transaction.Commit();
            }
            int order = first.SortOrder;
            first.SortOrder = second.SortOrder;
            second.SortOrder = order;
        }

        private static void Insert(SQLiteCommand cmd, Suggestion suggestion)
        {
            cmd.CommandText = "INSERT INTO suggestion(TYPE, DESCRIPTION, TEST_TYPE, SORT_ORDER) VALUES (@type, @description, @testType, @order)";
            cmd.Parameters.Clear();
            cmd.Parameters.AddWithValue("@type", suggestion.Type ?? "");
            cmd.Parameters.AddWithValue("@description", suggestion.Description);
            cmd.Parameters.AddWithValue("@testType", suggestion.TestType);
            cmd.Parameters.AddWithValue("@order", suggestion.SortOrder);
            cmd.ExecuteNonQuery();
        }

        // The analyzer's Templates\<file> (next to the exe its path setting names, else next to
        // stresslib\ / restlib\), read like the plugins read it: the header row holding 类型 and
        // 描述 within the first 20 rows (else row 1, columns A and B), then every non-empty row.
        // Falls back to the shipped list when there is no such file or it cannot be read.
        private static List<Suggestion> Import(string testType, string pathSetting, string libExe, string file, string[,] defaults)
        {
            List<string> candidates = new List<string>();
            string configured = Util.ResolveAppPath(ConfigurationManager.AppSettings[pathSetting]);
            if (!string.IsNullOrWhiteSpace(configured))
            {
                candidates.Add(Path.Combine(Path.GetDirectoryName(configured), "Templates", file));
            }
            candidates.Add(Path.Combine(Path.GetDirectoryName(Util.ResolveAppPath(libExe)), "Templates", file));
            foreach (string path in candidates)
            {
                if (!File.Exists(path))
                {
                    continue;
                }
                try
                {
                    List<Suggestion> imported = ReadExcel(path, testType);
                    if (imported.Count > 0)
                    {
                        _log.Info("Suggestion table: " + imported.Count + " " + testType + " suggestions imported from " + path);
                        return imported;
                    }
                }
                catch (Exception ex)
                {
                    _log.Warn("Could not import suggestions from " + path, ex);
                }
            }
            List<Suggestion> suggestions = new List<Suggestion>();
            for (int i = 0; i < defaults.GetLength(0); i++)
            {
                suggestions.Add(new Suggestion { Type = defaults[i, 0], Description = defaults[i, 1], TestType = testType, SortOrder = i + 1 });
            }
            _log.Info("Suggestion table: no " + file + " found; " + suggestions.Count + " default " + testType + " suggestions");
            return suggestions;
        }

        private static List<Suggestion> ReadExcel(string path, string testType)
        {
            List<Suggestion> suggestions = new List<Suggestion>();
            using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                IWorkbook workbook = new XSSFWorkbook(stream);
                ISheet sheet = workbook.GetSheetAt(0);
                DataFormatter formatter = new DataFormatter();
                int headerRow = 0, typeColumn = 0, descriptionColumn = 1;
                for (int r = sheet.FirstRowNum; r <= Math.Min(sheet.LastRowNum, sheet.FirstRowNum + 19); r++)
                {
                    IRow row = sheet.GetRow(r);
                    if (row == null)
                    {
                        continue;
                    }
                    int type = -1, description = -1;
                    foreach (ICell cell in row.Cells)
                    {
                        string text = formatter.FormatCellValue(cell).Trim();
                        if (text == "类型") type = cell.ColumnIndex;
                        else if (text == "描述") description = cell.ColumnIndex;
                    }
                    if (type >= 0 && description >= 0)
                    {
                        headerRow = r;
                        typeColumn = type;
                        descriptionColumn = description;
                        break;
                    }
                }
                for (int r = headerRow + 1; r <= sheet.LastRowNum; r++)
                {
                    IRow row = sheet.GetRow(r);
                    if (row == null)
                    {
                        continue;
                    }
                    string type = formatter.FormatCellValue(row.GetCell(typeColumn)).Trim();
                    string description = formatter.FormatCellValue(row.GetCell(descriptionColumn)).Trim();
                    if (description.Length > 0)
                    {
                        suggestions.Add(new Suggestion { Type = type, Description = description, TestType = testType, SortOrder = suggestions.Count + 1 });
                    }
                }
            }
            return suggestions;
        }

        private static SQLiteConnection Open(string databaseFile)
        {
            SQLiteConnection connection = new SQLiteConnection(new SQLiteConnectionStringBuilder
            {
                DataSource = databaseFile,
                FailIfMissing = true
            }.ToString());
            connection.Open();
            return connection;
        }

        // The current lists (2026-12-03): the standard user.db's suggestion table, ECG结论 rows
        // aside (those are DefaultEcgConclusions). Also in Templates\Sdiagnosis.xlsx / Rdiagnosis.xlsx.
        private static readonly string[,] DefaultStress =
        {
            { "冠脉病变", "考虑：存在冠脉病变可能（常见冠脉病变包括冠脉狭窄，心肌桥，非狭窄性冠脉硬化，冠脉微循环障碍等）" },
            { "检查建议", "建议结合临床及症状行冠脉CTA或冠脉造影检测。" },
            { "检查建议", "建议定期（3-6个月）复查HyperQ高频QRS检查，随访。" },
            { "冠脉狭窄", "不排除冠脉狭窄可能。" },
            { "心肌桥", "不排除心肌桥可能。" },
            { "冠脉微循环", "不排除冠脉微循环障碍可能。" },
            { "检查建议", "必要时，建议进一步进行心肌缺血检查及确诊，考虑ECT/核素心肌灌注显像等" },
            { "检查建议", "长期服药，定期复查肝肾功能、同型半胱氨酸、电解质等，以评估靶器官损伤。" },
            { "检查建议", "长期服药，定期复查HyperQ高频QRS检查，进一步疗效评估。" },
            { "检查建议", "建议定期复查心脏彩超。" },
            { "检查建议", "建议进行24小时动态心电图。" },
            { "检查建议", "建议定期复查血脂全套、血糖、血压等各项指标。" },
            { "检查建议", "建议进行脂蛋白LP（a）、神经酰胺的检测、离子通道遗传突变基因检测等检查，进一步分析冠脉相关风险" },
            { "检查建议", "建议一周后复查HyperQ高频QRS检查，再进一步心血管风险评估。" },
            { "注意事项", "【备注：运动负荷检测未达到目标心率（最大心率80%以上），不排除心率持续升高心肌缺血风险加重可能。】" },
            { "注意事项", "【备注：服用降血压、降血脂、降血糖、控制心率、扩张血管等药物，检测结果可能受到药物影响。】" },
            { "注意事项", "【备注：存在噪声导联，检测结果真实情况掩盖。】" },
            { "注意事项", "【备注：心肌供血指标，与血糖、血压、心率等相似，一天内不同时间或不同状态下，存在较大的生理性变化。本分析报告，仅针对检测时间及状态下对应的指标评估。】" },
            { "注意事项", "【备注：心血管疾病突发事件，多数都是在相应心血管指标处于异常或者极值状态下发生。因此，提前发现极值状态下的心血管异常指标，可预防心血管恶性事件的突发。】" },
            { "注意事项", "【备注：本次检测结论仅供临床参考。】" }
        };

        private static readonly string[,] DefaultRest =
        {
            { "心肌损伤", "静息状态下，存在轻度心肌损伤（心肌细胞活力状态）风险，不排除慢性心肌缺血、近期过度疲劳或长期精神/心理压力诱发心肌损伤风险。" },
            { "心肌损伤", "静息状态下，存在中度心肌损伤（心肌细胞活力状态）风险，不排除慢性心肌缺血、近期过度疲劳或长期精神/心理压力诱发心肌损伤风险。" },
            { "心肌损伤", "静息状态下，存在中高度心肌损伤（心肌细胞活力状态）风险，不排除慢性心肌缺血、近期过度疲劳或长期精神/心理压力诱发心肌损伤风险。" },
            { "心肌损伤", "静息状态下，存在严重心肌损伤（心肌细胞活力状态）风险，不排除慢性心肌缺血、近期过度疲劳或长期精神/心理压力诱发心肌损伤风险。" },
            { "检查建议", "不排除长期慢性缺血诱发潜在心衰及心律失常风险。" },
            { "检查建议", "存在诱发潜在心衰的发展趋势。" },
            { "检查建议", "建议进行24小时动态心电图，了解心脏搏动数量及频率等指标。" },
            { "检查建议", "建议定期复查心脏彩超。" },
            { "检查建议", "长期服药，定期复查肝肾功能、同型半胱氨酸、电解质等，以评估靶器官损伤。" },
            { "检查建议", "建议定期（3-6个月）复查HyperQ高频QRS检查，观察心肌缺血改善情况。" },
            { "注意事项", "【备注：服用降血压、降血脂、降血糖、控制心率、扩张血管等药物，检测结果可能受到药物影响。】" },
            { "注意事项", "【备注：存在噪声导联，检测结果可能会加重。】" },
            { "注意事项", "【备注：心肌供血指标，与血糖、血压、心率等相似，一天内不同时间或不同状态下，存在较大的生理性变化。本分析报告，仅针对检测时间及状态下对应的指标评估。】" },
            { "注意事项", "【备注：心血管疾病突发事件，多数都是在相应心血管指标处于异常或者极值状态下发生。因此，提前发现极值状态下的心血管异常指标，可预防心血管恶性事件的突发。】" }
        };

        // The lists shipped before. A table still holding exactly one of them was never edited,
        // so it is brought up to date (UpdateUneditedList).
        // Stress, as Templates\Sdiagnosis.xlsx (2026-10) until 2026-12-03.
        private static readonly string[,] FormerDefaultStress =
        {
            { "冠脉狭窄", "存在轻度（<50%）冠脉狭窄可能。" },
            { "冠脉狭窄", "存在中度（50-70%）冠脉狭窄可能。" },
            { "冠脉狭窄", "存在重度（>70%）冠脉狭窄可能。" },
            { "冠脉狭窄", "不排除冠脉狭窄可能。" },
            { "心肌桥", "不排除心肌桥可能。" },
            { "冠脉微循环", "不排除冠脉微循环障碍可能。" },
            { "检查建议", "建议行冠脉CTA或冠脉造影检测，进一步排除冠脉狭窄或心肌桥可能。" },
            { "检查建议", "必要时，建议进一步进行心肌缺血检查及确诊，考虑ECT/核素心肌灌注显像等" },
            { "检查建议", "长期服药，定期复查肝肾功能、同型半胱氨酸、电解质等，以评估靶器官损伤。" },
            { "检查建议", "长期服药，定期复查HyperQ高频QRS检查，进一步疗效评估。" },
            { "检查建议", "建议定期复查心脏彩超。" },
            { "检查建议", "建议进行24小时动态心电图。" },
            { "检查建议", "建议定期复查血脂全套、血糖、血压等各项指标。" },
            { "检查建议", "建议进行脂蛋白LP（a）、神经酰胺的检测、离子通道遗传突变基因检测等检查，进一步分析冠脉相关风险" },
            { "检查建议", "建议定期（3-6个月）复查HyperQ高频QRS检查，随访。" },
            { "检查建议", "建议一周后复查HyperQ高频QRS检查，再进一步心血管风险评估。" },
            { "注意事项", "【备注：运动负荷检测未达到目标心率（最大心率80%以上），不排除心率持续升高心肌缺血风险加重可能。】" },
            { "注意事项", "【备注：服用降血压、降血脂、降血糖、控制心率、扩张血管等药物，检测结果可能受到药物影响。】" },
            { "注意事项", "【备注：存在噪声导联，检测结果真实情况掩盖。】" },
            { "注意事项", "【备注：心肌供血指标，与血糖、血压、心率等相似，一天内不同时间或不同状态下，存在较大的生理性变化。本分析报告，仅针对检测时间及状态下对应的指标评估。】" },
            { "注意事项", "【备注：心血管疾病突发事件，多数都是在相应心血管指标处于异常或者极值状态下发生。因此，提前发现极值状态下的心血管异常指标，可预防心血管恶性事件的突发。】" },
            { "注意事项", "【备注：本次检测结论仅供临床参考。】" }
        };

        // Rest, 2026-11-06 until 2026-12-03.
        private static readonly string[,] Rest20261106 =
        {
            { "心肌损伤", "静息状态下，存在轻度心肌损伤（心肌细胞活力状态）风险，不排除新冠后遗症、慢性心肌缺血、近期过度疲劳或长期精神/心理压力诱发心肌损伤风险。" },
            { "心肌损伤", "静息状态下，存在中度心肌损伤（心肌细胞活力状态）风险，不排除新冠后遗症、慢性心肌缺血、近期过度疲劳或长期精神/心理压力诱发心肌损伤风险。" },
            { "心肌损伤", "静息状态下，存在中高度心肌损伤（心肌细胞活力状态）风险，不排除新冠后遗症、慢性心肌缺血、近期过度疲劳或长期精神/心理压力诱发心肌损伤风险。" },
            { "心肌损伤", "静息状态下，存在严重心肌损伤（心肌细胞活力状态）风险，不排除新冠后遗症、慢性心肌缺血、近期过度疲劳或长期精神/心理压力诱发心肌损伤风险。" },
            { "检查建议", "不排除长期慢性缺血诱发潜在心衰及心律失常风险。" },
            { "检查建议", "存在诱发潜在心衰的发展趋势。" },
            { "检查建议", "建议进行24小时动态心电图，了解心脏搏动数量及频率等指标。" },
            { "检查建议", "建议定期复查心脏彩超。" },
            { "检查建议", "长期服药，定期复查肝肾功能、同型半胱氨酸、电解质等，以评估靶器官损伤。" },
            { "检查建议", "建议定期（3-6个月）复查HyperQ高频QRS检查，观察心肌缺血改善情况。" },
            { "注意事项", "【备注：服用降血压、降血脂、降血糖、控制心率、扩张血管等药物，检测结果可能受到药物影响。】" },
            { "注意事项", "【备注：存在噪声导联，检测结果可能会加重。】" },
            { "注意事项", "【备注：心肌供血指标，与血糖、血压、心率等相似，一天内不同时间或不同状态下，存在较大的生理性变化。本分析报告，仅针对检测时间及状态下对应的指标评估。】" },
            { "注意事项", "【备注：心血管疾病突发事件，多数都是在相应心血管指标处于异常或者极值状态下发生。因此，提前发现极值状态下的心血管异常指标，可预防心血管恶性事件的突发。】" }
        };

        // Rest, before 2026-11-06.
        private static readonly string[,] FormerDefaultRest =
        {
            { "冠脉狭窄", "存在轻度（<50%）冠脉狭窄可能。" },
            { "冠脉狭窄", "存在中度（50-70%）冠脉狭窄可能。" },
            { "冠脉狭窄", "存在重度（>70%）冠脉狭窄可能。" },
            { "心肌桥", "不排除心肌桥可能。" },
            { "冠脉微循环", "不排除冠脉微循环障碍可能。" },
            { "检查建议", "建议进行24小时动态心电图，了解心脏搏动数量及频率等指标。" },
            { "检查建议", "长期服药，定期复查肝肾功能、同型半胱氨酸、电解质等，以评估靶器官损伤。" },
            { "检查建议", "建议心脏彩超，排除先天性结构问题。" },
            { "检查建议", "建议行冠脉CTA或冠脉造影检测，进一步排除冠脉狭窄或心肌桥可能。" },
            { "检查建议", "建议定期复查血脂全套、血糖、血压等各项指标。" },
            { "检查建议", "建议定期（3-7个月）复查HyperQ高频QRS检查，观察心肌缺血改善情况。" },
            { "注意事项", "【备注：运动负荷检测未达到目标心率（最大心率80%以上），检测结果可能会加重。】" },
            { "注意事项", "【备注：服用降血压、降血脂、降血糖、控制心率、扩张血管等药物，检测结果可能受到药物影响。】" },
            { "注意事项", "【备注：存在噪声导联，检测结果可能会加重。】" },
            { "注意事项", "【备注：心肌供血指标，与血糖、血压、心率等相似，一天内不同时间或不同状态下，存在较大的生理性变化。本分析报告，仅针对检测时间及状态下对应的指标评估。】" },
            { "注意事项", "【备注：心血管疾病突发事件，多数都是在相应心血管指标处于异常或者极值状态下发生。因此，提前发现极值状态下的心血管异常指标，可预防心血管恶性事件的突发。】" }
        };
    }
}
