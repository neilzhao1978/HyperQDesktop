using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;

namespace BspUniform1.NpgSqlUtils
{
    public interface INpgSqlDataContext : IDisposable
    {
        INpgsqlNameTranslator Translator { get; }
        DataTable Query(string query, params NpgsqlParameter[] parameters);
        int Execute(string query, params NpgsqlParameter[] parameters);

        /// <summary>
        ///
        /// </summary>
        INpgSqlDataContext MapComposite<T>(string name) where T : new();
    }
}