using MySql.Data.MySqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Emprestimos.Storage
{
    internal class EmprestimosRepository
    {
        async internal static Task<ArrayList> FindAll()
        {
            ArrayList list = new();

            // TODO: Use DependencyInjection
            using var conn = Database.NewConnection();
            conn.Open();

            string sql = "SELECT CONCAT(T2.id, ' | ', T2.descricao, ' | ', T1.usuario, ' | ', IFNULL(T1.observacao, '')) " +
                "AS emprestimo FROM `emprestimo` T1 " +
                "INNER JOIN `item` T2 ON T1.item_id = T2.id " +
                "WHERE T1.devolucao IS NULL " +
                "ORDER BY T1.item_id ASC;";

            using var sqlCommand = new MySqlCommand(sql, conn);
            using var dataReader = await sqlCommand.ExecuteReaderAsync();
            // Reads each row from DataReader
            while (dataReader.Read())
            {
                list.Add(dataReader.GetString("emprestimo"));
            }

            return list;
        }
    }
}
