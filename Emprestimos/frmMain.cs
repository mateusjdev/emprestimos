/**
 * Emprestimos - Programa para emprestimo de chaves e equipamentos para alunos e professores.
 * 
 * Author: Evandro Abu Kamel
 * Company: Pontifícia Universidade Católica de Minas Gerais
 * Copyright: Evandro Abu Kamel © 2017
 * Description: This is the file of the formMain class, responsable for the application main window.
 **/

using Emprestimos.Libs;
using Emprestimos.Storage;
using Emprestimos.Views;
using MySql.Data.MySqlClient;
using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.DirectoryServices;
using System.DirectoryServices.AccountManagement;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Emprestimos
{
    public partial class frmMain : Form
    {
        public static frmMain Instance;

        // Items selected from listboxes
        private string[] selectedItems;
        private string[] selectedEmprestimos;

        // MRE - Workers
        private readonly ManualResetEvent dataFetchEvent = new ManualResetEvent(true);
        BackgroundWorker workerDataFetch = new BackgroundWorker();
        private bool fetchData = false;

        // Callbacks
        public delegate void ItemBoxCallback(ListBox lb);
        public delegate void EmprestimoBoxCallback(ListBox lb);

        // MySQL connection attributes
        public static MySqlConnection dbConn;
        public static MySqlDataAdapter dbAdapter;
        public static DataSet dbDataSet;

        public frmMain()
        {
            InitializeComponent();
            Instance = this;

            // Set Version and Developer
            Text += $" {AppInfo.Version}";

            selectedEmprestimos = [];
            selectedItems = [];

            // Creates and starts the worker for refresh the itemdBox and emprestimoBox
            try
            {
                workerDataFetch.DoWork += new DoWorkEventHandler(WorkerDataFetch);
                workerDataFetch.RunWorkerAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnFormTiposItem_Click(object sender, EventArgs e)
        {
            Form formTiposItemInstance = new frmTiposItem();
            formTiposItemInstance.Show();
        }

        private void btnFormItens_Click(object sender, EventArgs e)
        {
            Form formItensInstance = new frmItens();
            formItensInstance.Show();
        }

        private void btnFormHistory_Click(object sender, EventArgs e)
        {
            Form fornHistInstance = new frmHistory();
            fornHistInstance.Show();
        }

        /* Load the users logged from arraylist to a listbox and make it reload */
        public async void itemBoxLoad(ListBox lb)
        {
            ArrayList itemList = null;
            try
            {
                itemList = await ItemsRepository.FindAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Não foi possível realizar a conexão com a base de dados.\n\n{ex.Message}",
                    "Erro na conexão.",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                    );
                return;
            }

            Application.DoEvents();
            if (lb.InvokeRequired)
            {
                ItemBoxCallback fbc = new(itemBoxLoad);
                Invoke(fbc, lb);
            }
            else
            {
                lb.Items.Clear();

                // Loads the userList to a listbox
                foreach (string item in itemList)
                {
                    lb.Items.Add(item);
                }

                lb.Refresh();
                Application.DoEvents();

                foreach (string item in selectedItems)
                {
                    if (lb.Items.Contains(item))
                    {
                        lb.SelectedItems.Add(item);
                    }
                }
            }
        }

        /* Load the users logged from arraylist to a listbox and make it reload */
        public async void emprestimoBoxLoad(ListBox lb)
        {
            ArrayList emprestimoList = null;
            try
            {
                emprestimoList = await EmprestimosRepository.FindAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Não foi possível realizar a conexão com a base de dados.\n\n{ex.Message}",
                    "Erro na conexão.",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                    );
                return;
            }

            Application.DoEvents();
            if (lb.InvokeRequired)
            {
                EmprestimoBoxCallback fbc = new(emprestimoBoxLoad);
                Invoke(fbc, lb);
            }
            else
            {
                lb.Items.Clear();

                // Loads the userList to a listbox
                foreach (string emprestimo in emprestimoList)
                {
                    lb.Items.Add(emprestimo);
                }

                lb.Refresh();
                Application.DoEvents();

                foreach (string item in selectedEmprestimos)
                {
                    if (lb.Items.Contains(item))
                    {
                        lb.SelectedItems.Add(item);
                    }
                }
            }
        }

        // Time-consuming code that is supossed to not block
        void WorkerDataFetch(object sender, DoWorkEventArgs e)
        {
            while (true)
            {
                emprestimoBoxLoad(emprestimoBox);
                itemBoxLoad(itemBox);
                Application.DoEvents();

                if (!fetchData && dataFetchEvent.WaitOne(30000))
                {
                    dataFetchEvent.Reset();
                }
                else
                {
                    dataFetchEvent.Set();
                    fetchData = false;
                }
            }
        }

        void RequestDataFetch()
        {
            fetchData = true;
        }

        /* Get the selected values od Items */
        private void itemBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedItems = new string[itemBox.SelectedItems.Count];
            itemBox.SelectedItems.CopyTo(selectedItems, 0);
        }

        /* Get the selected values of Emprestimos */
        private void emprestimoBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedEmprestimos = new string[emprestimoBox.SelectedItems.Count];
            emprestimoBox.SelectedItems.CopyTo(selectedEmprestimos, 0);
        }

        private void btnAddFree_Click(object sender, EventArgs e)
        {
            AdicionarEmprestimo();
        }

        public void AdicionarEmprestimo(string note = "")
        {
            // If there is some selected item
            if (itemBox.SelectedItems.Count <= 0)
            {
                return;
            }

            Cursor.Current = Cursors.WaitCursor;

            try
            {
                // Create MySQL connection
                using MySqlConnection conn = Database.NewConnection();
                conn.Open();
                    try
                    {
                        // Open the connection
                        tempConn.Open();

                string username = null;
                bool credential, success = false;
                        int returnCode;
                        string displayName = "";
                        string userLastOU = "";
                        do
                        {
                            // Verifies user credentials
                            userName = null;
                            credential = GetCredentialsVistaAndUp(Database.Domain, out userName, out returnCode);

                string displayName = "";
                string userLastOU = "";

                while (true)
                {
                    // Verifies user credentials
                    credential = GetCredentialsVistaAndUp(Database.Domain, out username, out int returnCode);

                    // If Cancel clicked
                    if (returnCode == 1223)
                    {
                        break;
                    }

                    // Get user info
                    GetDomainUserInfo(username.ToString(), out displayName, out userLastOU);

                    Application.DoEvents();
                            {
                                if (credential && itemBox.SelectedItems.Count > 0)
                                {
                                    for (int i = 0; i < itemBox.SelectedItems.Count; i++)
                                    {
                                        // Retrieves each of the selected items
                                        string item = itemBox.SelectedItems[i].ToString();
                                        string[] itemData = item.Split('|');
                                        item = itemData[0].Trim();

                    if (!credential)
                    {
                        MessageBox.Show("Usuário ou senha incoretos!");
                        continue;
                    }
                                        {
                                            if (itemAvailableList.HasRows)
                                                itemAvailable = false;
                                        }

                    // Pergunta se o usuário pode receber o item
                    DialogResult dialogResult = MessageBox.Show(
                        $"USUÁRIO: {username}\n" +
                        $"NOME: {displayName}\n" +
                        $"SETOR / CURSO: {userLastOU}\n\n" +
                        "Você confirma o empréstimo?",
                        "Confirmar empréstimo",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                        );
                                        else
                                        {
                                            MessageBox.Show("Este ítem não está disponível para empréstimo!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                        }
                                    }

                    if (dialogResult != DialogResult.Yes)
                                    {
                                        MessageBox.Show(String.Format("Item(s) emprestado(s) para {0} do curso {1}.", displayName.ToUpper(), userLastOU.ToUpper()),
                                            "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Usuário ou senha incoretos!");
                                }
                            }
                        } while (credential == false && returnCode != 1223);

                        RequestDataFetch();
                        dataFetchEvent.Set();
                    }
                    catch (MySqlException ex)
                    {
                        break;
                    }

                    // TODO: Can SelectedItems be changed beetween credential validation (ui locked?)
                    bool hasItemSelected = itemBox.SelectedItems.Count > 0;
                    if (credential && hasItemSelected)
                    {
                        for (int i = 0; i < itemBox.SelectedItems.Count; i++)
                        {
                            // Retrieves each of the selected items
                            string itemId = itemBox.SelectedItems[i].ToString();
                            string[] itemData = itemId.Split('|');
                            itemId = itemData[0].Trim();

                            // Verifies if the item is availeble
                            bool estaEmprestado = EmprestimosRepository.IsBorrowed(conn, itemId);
                            if (estaEmprestado)
                            {
                                MessageBox.Show(
                                    $"Este ítem não está disponível para empréstimo!\n\n{itemData[0]}\n{itemData[1]}\n{itemData[2]}",
                                    "Atenção",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning
                                    );
                            }
                            else
                            {
                                success = EmprestimosRepository.Borrow(conn, itemId, username, note);
                            }
                        }

                        if (success)
                        {
                            MessageBox.Show(
                                $"Item(s) emprestado(s) para {displayName.ToUpper()} do curso {userLastOU.ToUpper()}.",
                                "Sucesso",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                                );
                        }
                    }
                }

                RequestDataFetch();
                dataFetchEvent.Set();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Houve algum problema durante a realização do empréstimo.\n\n{ex.Message}", "Falha", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Houve algum erro no processo do empréstimo.\n\n{ex.Message}", "Falha", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            Cursor.Current = Cursors.Default;
        }

        private void btnEmprestarObs_Click(object sender, EventArgs e)
        {
            if (itemBox.SelectedItems.Count > 0)
            {
                Form frmObservacao = new frmObservacao();
                frmObservacao.Show();
            }
        }

        /* Finish the loan of a item */
        private void btnDelFree_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            // If there is some selected item
            if (emprestimoBox.SelectedItems.Count > 0)
            {
                // Create MySQL connection
                using (MySqlConnection tempConn = Database.NewConnection())
                {
                    try
                    {
                        // Open the connection
                        tempConn.Open();

                        string userName;
                        bool credential, success = false;
                        int returnCode;
                        do
                        {
                            // Verifies user credentials
                            userName = null;
                            credential = GetCredentialsVistaAndUp(Database.Domain, out userName, out returnCode);
                            Application.DoEvents();

                            if (returnCode != 1223)
                            {
                                if (credential && emprestimoBox.SelectedItems.Count > 0)
                                {
                                    for (int i = 0; i < emprestimoBox.SelectedItems.Count; i++)
                                    {
                                        // Retrieves each of the selected items
                                        string item = emprestimoBox.SelectedItems[i].ToString();
                                        string[] itemData = item.Split('|');
                                        item = itemData[0].Trim();
                                        string itemDesc = itemData[1].Trim();
                                        string usuario = itemData[2].Trim();

                                        // Verifica se o usuario autenticado foi o que retirou o item
                                        //if (userName.CompareTo(usuario) == 0)
                                        //{
                                        // Adds a new emprestimo
                                        string sqlFinishEmprestimoComm = "UPDATE `emprestimo` SET " +
                                                                            " devolucao = NOW(), " +
                                                                            " conferente = '" + userName + "' " +
                                                                        " WHERE item_id = " + item +
                                                                            " AND usuario = '" + usuario + "' " +
                                                                            " AND devolucao IS NULL;";
                                        using (MySqlCommand finishEmprestimoComm = new MySqlCommand(sqlFinishEmprestimoComm, tempConn))
                                        {
                                            success = finishEmprestimoComm.ExecuteNonQuery() > 0;
                                        }
                                        //}
                                        //else
                                        //{
                                        //	MessageBox.Show("O item " + itemDesc + " não foi retirado por " + userName);
                                        //}
                                    }

                                    if (success)
                                    {
                                        MessageBox.Show("Item(s) devolvido(s) com sucesso.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Usuário ou senha incoretos!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                            }
                        } while (credential == false && returnCode != 1223);

                        fetchData = true;
                        dataFetchEvent.Set();
                    }
                    catch (MySqlException ex)
                    {
                        MessageBox.Show("emprestimo: Houve algum problema durante a devolução do ítem.\n" + ex.Message, "Falha", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("emprestimo: Houve algum erro no processo da devolução.\n" + ex.Message, "Falha", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            Cursor.Current = Cursors.Default;
        }

        // Os métodos abaixo fazem parte do processo de autenticação do usuario.

        public static bool GetCredentialsVistaAndUp(string serverName, out string userName, out int returnCode)
        {
            CredUI.CREDUI_INFO credui = new CredUI.CREDUI_INFO();
            credui.pszCaptionText = "Autenticação";
            credui.pszMessageText = "Por favor, entre com usuário e senha para " + serverName;
            credui.cbSize = Marshal.SizeOf(credui);
            uint authPackage = 0;
            IntPtr outCredBuffer = new IntPtr();
            uint outCredSize;
            bool save = false;
            int result = CredUI.CredUIPromptForWindowsCredentials(
                ref credui,
                0,
                ref authPackage,
                IntPtr.Zero,
                0,
                out outCredBuffer,
                out outCredSize,
                ref save,
                1 /* Generic */
                );
            /*
			 * CredUIPromptForWindowsCredentials RETURNS
			 * 0	=	OK
			 * 
			 * 1223	=	ERROR_CANCELLED
			 */
            var usernameBuf = new StringBuilder(100);
            var passwordBuf = new StringBuilder(100);
            var domainBuf = new StringBuilder(100);

            // Verifies the credentials
            bool valid = false;
            userName = null;

            int maxUserName = 100;
            int maxDomain = 100;
            int maxPassword = 100;
            //if (result == 0)
            {
                if (CredUI.CredUnPackAuthenticationBuffer(0, outCredBuffer, outCredSize, usernameBuf, ref maxUserName,
                                                   domainBuf, ref maxDomain, passwordBuf, ref maxPassword))
                {
                    //TODO: ms documentation says we should call this but i can't get it to work
                    //SecureZeroMem(outCredBuffer, outCredSize);

                    // Verifies the credentials
                    using (PrincipalContext domainContext = new PrincipalContext(ContextType.Domain))
                    {
                        valid = domainContext.ValidateCredentials(
                            usernameBuf.ToString(),
                            passwordBuf.ToString(),
                            ContextOptions.Negotiate
                            );
                    }

                    // Clear the memory allocated by CredUIPromptForWindowsCredentials 
                    CredUI.CoTaskMemFree(outCredBuffer);
                    /*networkCredential = new NetworkCredential()
					{
						UserName = usernameBuf.ToString(),
						Password = passwordBuf.ToString(),
						Domain = domainBuf.ToString()
					};*/
                    userName = usernameBuf.ToString();
                }
            }

            returnCode = result;
            return valid;
        }

        private void frmMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            Environment.Exit(0);
        }

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            Environment.Exit(0);
        }

        /* Detects if hit ENTER and clear the input */
        private void txtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode.ToString() == Keys.Enter.ToString())
            {
                txtBarcode.Clear();
            }
        }

        /* Get the item code and select it on the itemsBox */
        private void txtBarcode_TextChanged(object sender, EventArgs e)
        {
            return;
            // TODO: Filter Itens
            /*
            string barcode = txtBarcode.Text.Trim();
            int index = itemBox.FindString($"{barcode} |");
            if (index >= 0)
            {
                itemBox.SetSelected(index, true);
            }
            txtBarcode.Focus();
            */
        }

        /* Clear the selected items */
        private void txtBarcode_MouseClick(object sender, MouseEventArgs e)
        {
            itemBox.SelectedItems.Clear();
        }

        /* Get the Temprestimos from the given Matricula */
        private void txtMatricula_TextChanged(object sender, EventArgs e)
        {
            string matricula = txtMatricula.Text.Trim();
            if (matricula.Length > 0)
            {
                emprestimoBox.ClearSelected();
                for (int i = 0; i < emprestimoBox.Items.Count; i++)
                {
                    if (emprestimoBox.Items[i].ToString().Contains(matricula))
                    {
                        emprestimoBox.SetSelected(i, true);
                    }
                }
            }
            else
            {
                emprestimoBox.ClearSelected();
            }
        }

        /* Pesquisa o nome completo e a OU de um usuário */
        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            string usuario = txtPesqUsuario.Text.Trim();
            string displayName = "", userLastOU = "";

            if (usuario != String.Empty)
            {
                // Get user parent OU
                GetDomainUserInfo(usuario, out displayName, out userLastOU);
                MessageBox.Show("USUÁRIO: " + usuario + "\nNOME: " + displayName + "\nSETOR / CURSO: " + userLastOU, "Dados do usuário", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            Cursor.Current = Cursors.Default;
        }

        /* Busca o nome e a OU do usuário */
        private void GetDomainUserInfo(string username, out string displayName, out string userLastOU)
        {
            displayName = "";
            userLastOU = "";

            // Get user user info
            using (PrincipalContext domainContext = new PrincipalContext(ContextType.Domain))
            {
                try
                {
                    // Retreive a user
                    UserPrincipal user = UserPrincipal.FindByIdentity(domainContext, username.ToString());

                    // Retreive the container
                    DirectoryEntry deUser = user.GetUnderlyingObject() as DirectoryEntry;
                    DirectoryEntry deUserContainer = deUser.Parent;
                    string[] ouList = deUserContainer.Properties["distinguishedName"].Value.ToString().Split(',');
                    displayName = deUser.Properties["DisplayName"].Value.ToString();
                    userLastOU = ouList.Length > 0 ? ouList[0].Replace("OU=", "") : "NAO ENCONTRADO";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("emprestimo: Houve algum erro ao pesquisar o usuário.\n" + ex.Message, "Falha", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /* Ao teclar ENTER executa o clique no botão Pesquisar */
        private void txtPesqUsuario_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnPesquisar_Click(this, new EventArgs());
            }
        }

        private void BtnAbout_Click(object sender, EventArgs e)
        {
            AboutView aboutView = new AboutView();
            aboutView.Show();
        }
    }
}
