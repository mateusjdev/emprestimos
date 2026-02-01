using MySql.Data.MySqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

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

        internal static bool IsBorrowed(MySqlConnection conn, string itemId)
        {
            string sql = $"SELECT id FROM `emprestimo` WHERE item_id = {itemId} AND devolucao IS NULL;";
            using MySqlCommand sqlCommand = new MySqlCommand(sql, conn);
            using MySqlDataReader dataReader = sqlCommand.ExecuteReader();
            return dataReader.HasRows;
        }

        // Adds a new emprestimo
        internal static bool Borrow(MySqlConnection conn, string itemId, string username, string note)
        {
            string sql = "INSERT INTO `emprestimo`" +
                "(`item_id`, `retirada`, `usuario`, `observacao`)" +
                $"VALUES({itemId}, NOW(), '{username}', '{note}');";
            using MySqlCommand sqlCommand = new MySqlCommand(sql, conn);
            return sqlCommand.ExecuteNonQuery() > 0;
        }

        internal static bool Return(MySqlConnection conn, string username, ItemEmprestado ie)
        {
            string sql = "UPDATE `emprestimo` SET devolucao = NOW(), " +
                $"conferente = '{username} ' " +
                $"WHERE item_id = {ie.ItemId} " +
                $"AND usuario = '{ie.CodPessoa}' " +
                "AND devolucao IS NULL;";
            using MySqlCommand finishEmprestimoComm = new MySqlCommand(sql, conn);
            return finishEmprestimoComm.ExecuteNonQuery() > 0;
        }
    }
}
