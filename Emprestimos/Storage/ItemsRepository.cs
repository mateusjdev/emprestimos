using MySql.Data.MySqlClient;
using System.Collections;
using System.Data;
using System.Threading.Tasks;

namespace Emprestimos.Storage
{
    internal class ItemsRepository
    {

        /* Get the emprestimos from database and load them in a arraylist */
        async internal static Task<ArrayList> FindAll()
        {
            ArrayList list = new();

            // TODO: Use DependencyInjection
            using var conn = Database.NewConnection();
            conn.Open();

            string sql = "SELECT DISTINCT " +
                "T1.tipo_item_id, T1.id, " +
                "CONCAT(T1.id, ' | ', T1.descricao) AS item " +
                "FROM `item` T1 " +
                "LEFT OUTER JOIN `emprestimo` T2 ON T1.id = T2.item_id " +
                "WHERE T1.id NOT IN (" +
                    "SELECT T3.item_id FROM `emprestimo` T3 " +
                    "WHERE T3.devolucao IS NULL AND T3.item_id = T1.id" +
                ") " +
                "OR T2.item_id IS NULL " +
                "ORDER BY T1.tipo_item_id ASC, T1.id ASC;";

            using var sqlCommand = new MySqlCommand(sql, conn);
            using var dataReader = await sqlCommand.ExecuteReaderAsync();
            // Reads each row from DataReader
            while (dataReader.Read())
            {
                list.Add(dataReader.GetString("item"));
            }

            return list;
        }
    }
}
