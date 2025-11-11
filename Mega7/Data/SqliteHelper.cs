using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mega7.Data
{
    public class SqliteHelper
    {
        private readonly string _connectionString;

        public SqliteHelper(string databasePath)
        {
            _connectionString = $"Data Source={databasePath}";
        }

        /// <summary>
        /// Executa comandos SQL que não retornam dados (INSERT, UPDATE, DELETE, CREATE TABLE)
        /// </summary>
        public void ExecuteNonQuery(string sql, Dictionary<string, object>? parametros = null)
        {
            using var conexao = new SqliteConnection(_connectionString);
            conexao.Open();

            using var comando = conexao.CreateCommand();
            comando.CommandText = sql;

            if (parametros != null)
            {
                foreach (var p in parametros)
                    comando.Parameters.AddWithValue(p.Key, p.Value ?? DBNull.Value);
            }

            comando.ExecuteNonQuery();
        }

        /// <summary>
        /// Executa SELECTs e retorna os resultados em um DataTable
        /// </summary>
        public DataTable ExecuteQuery(string sql, Dictionary<string, object>? parametros = null)
        {
            using var conexao = new SqliteConnection(_connectionString);
            conexao.Open();

            using var comando = conexao.CreateCommand();
            comando.CommandText = sql;

            if (parametros != null)
            {
                foreach (var p in parametros)
                    comando.Parameters.AddWithValue(p.Key, p.Value ?? DBNull.Value);
            }

            using var reader = comando.ExecuteReader();
            var tabela = new DataTable();
            tabela.Load(reader);
            return tabela;
        }
    }
}
