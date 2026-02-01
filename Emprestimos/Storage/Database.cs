using Ini;
using MySql.Data.MySqlClient;
using System;
using System.IO;
using System.Windows.Forms;

namespace Emprestimos.Storage
{
    internal class Database
    {
        // private static string fileServer;
        private static string domain;
        private static string dbServer, dbName, dbPort, dbUser, dbPassword;
        private const string configFileName = "emprestimos-config.ini";

        public static MySqlConnection NewConnection()
        {
            MySqlConnection connection = null;

            // Try to read the configuration file for database connection
            try
            {
                // TODO: Create a new path to store config
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), configFileName);
                // TODO: Pull config from serverConfigFile
                IniFile localConfigFile = new IniFile(filePath);
                // fileServer = localConfigFile.IniReadValue("Config", "FileServer");

                // TODO: Read config unique time
                // Sets the connection variables
                dbServer = localConfigFile.IniReadValue("Config", "DbServer");
                domain = localConfigFile.IniReadValue("Config", "Domain");
                dbName = localConfigFile.IniReadValue("Config", "Database");
                dbPort = localConfigFile.IniReadValue("Config", "Port");
                dbUser = localConfigFile.IniReadValue("Config", "User");
                dbPassword = localConfigFile.IniReadValue("Config", "Password");

                // Create the MySQL connection
                connection = new MySqlConnection(
                    $"server={dbServer};" +
                    $"port={dbPort};" +
                    $"database={dbName};" +
                    $"uid={dbUser};" +
                    $"pwd={dbPassword};" +
                    "sslmode=disabled"
                    );
            }
            // TODO: Rework exceptions
            catch (FileNotFoundException ex)
            {
                MessageBox.Show($"O arquivo de configuração não foi encontrado.\n\n{ex.Message}", "Storage.NewConnection");
            }
            catch (Exception ex) when (ex is DirectoryNotFoundException || ex is IOException)
            {
                MessageBox.Show($"O caminho do arquivo de configuração é inválido.\n\n{ex.Message}", "Storage.NewConnection");
            }
            // catch (MySqlException ex)
            catch (Exception ex)
            {
                MessageBox.Show($"Não foi possível realizar a conexão com o MySQL.\n\n{ex.Message}", "Storage.NewConnection");
            }
            return connection;
        }

        // TODO: Always null?
        public static string Domain
        {
            get { return domain; }
        }
    }
}
