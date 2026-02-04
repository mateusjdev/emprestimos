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
using System.DirectoryServices.ActiveDirectory;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Emprestimos.Libs.CredUI;

namespace Emprestimos
{
    public partial class frmMain : Form
    {
        public static frmMain Instance;

        // 30000 ms - 30s
        private const int FetchDataIntervalMilliseconds = 30000;

        // Items selected from listboxes
        private string[] selectedItems;
        private string[] selectedEmprestimos;

        // MRE - Workers
        private readonly ManualResetEvent dataFetchEvent = new ManualResetEvent(true);
        private readonly BackgroundWorker workerDataFetch = new BackgroundWorker();
        private bool fetchData = false;

        // Callbacks
        public delegate void BoxCallback_ItensLivres(ListBox lb);
        public delegate void BoxCallback_ItensEmprestados(ListBox lb);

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
                dataFetchEvent.Reset();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnFormTiposItem_Click(object sender, EventArgs e)
        {
            AbrirJanelaTiposItem();
        }

        private void btnFormItens_Click(object sender, EventArgs e)
        {
            AbrirJanelaItem();
        }

        private void btnFormHistory_Click(object sender, EventArgs e)
        {
            AbrirJanelaHistorico();
        }

        /* Load the users logged from arraylist to a listbox and make it reload */
        public async void BoxLoad_ItensLivres(ListBox lb)
        {
            ArrayList itensLivres = null;
            try
            {
                itensLivres = await ItemsRepository.FindAll();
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
                BoxCallback_ItensLivres fbc = new(BoxLoad_ItensLivres);
                Invoke(fbc, lb);
            }
            else
            {
                lb.Items.Clear();

                // Loads the userList to a listbox
                foreach (string item in itensLivres)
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
        public async void BoxLoad_ItensEmprestados(ListBox lb)
        {
            ArrayList itensEmprestados = null;
            try
            {
                itensEmprestados = await EmprestimosRepository.FindAll();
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
                BoxCallback_ItensEmprestados fbc = new(BoxLoad_ItensEmprestados);
                Invoke(fbc, lb);
            }
            else
            {
                lb.Items.Clear();

                // Loads the userList to a listbox
                foreach (string emprestimo in itensEmprestados)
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
                BoxLoad_ItensEmprestados(itensEmprestadosBox);
                BoxLoad_ItensLivres(itensLivresBox);
                Application.DoEvents();

                if (!fetchData && dataFetchEvent.WaitOne(FetchDataIntervalMilliseconds))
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
            dataFetchEvent.Set();
        }

        /* Get the selected values od Items */
        private void itemBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedItems = new string[itensLivresBox.SelectedItems.Count];
            itensLivresBox.SelectedItems.CopyTo(selectedItems, 0);
        }

        /* Get the selected values of Emprestimos */
        private void emprestimoBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedEmprestimos = new string[itensEmprestadosBox.SelectedItems.Count];
            itensEmprestadosBox.SelectedItems.CopyTo(selectedEmprestimos, 0);
        }

        private void btnAddFree_Click(object sender, EventArgs e)
        {
            AdicionarEmprestimo();
        }

        public void AdicionarEmprestimo(string note = "")
        {
            // If there is some selected item
            if (itensLivresBox.SelectedItems.Count <= 0)
            {
                return;
            }

            Cursor.Current = Cursors.WaitCursor;

            try
            {
                // Create MySQL connection
                using MySqlConnection conn = Database.NewConnection();
                conn.Open();

                string username = null;
                bool credential;

                string displayName = "";
                string userLastOU = "";

                while (true)
                {
                    // Verifies user credentials
                    credential = GetCredentialsVistaAndUp(Database.Domain, out username, out var returnCode);

                    // If Cancel clicked
                    if (returnCode == CredUIPromptForWindowsCredentialsReturnCode.Canceled)
                    {
                        break;
                    }

                    // Get user info
                    GetDomainUserInfo(username.ToString(), out displayName, out userLastOU);

                    Application.DoEvents();

                    if (!credential)
                    {
                        MessageBox.Show("Usuário ou senha incoretos!");
                        continue;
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

                    if (dialogResult != DialogResult.Yes)
                    {
                        break;
                    }

                    bool success = false;

                    for (int i = 0; i < itensLivresBox.SelectedItems.Count; i++)
                    {
                        // Retrieves each of the selected items
                        var il = ItemLivre.Parse(itensLivresBox.SelectedItems[i].ToString());

                        // Verifies if the item is availeble
                        bool estaEmprestado = EmprestimosRepository.IsBorrowed(conn, il.Id);
                        if (estaEmprestado)
                        {
                            MessageBox.Show(
                                $"Este ítem não está disponível para empréstimo!\n\n{il.Id}\n{il.Descricao}",
                                "Atenção",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                                );
                        }
                        else
                        {
                            success = EmprestimosRepository.Borrow(conn, il.Id, username, note);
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

                    break;
                }

                RequestDataFetch();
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
            if (itensLivresBox.SelectedItems.Count > 0)
            {
                Form frmObservacao = new frmObservacao();
                frmObservacao.Show();
            }
        }

        /* Finish the loan of a item */
        private void btnDelFree_Click(object sender, EventArgs e)
        {
            // If there is some selected item
            if (itensEmprestadosBox.SelectedItems.Count <= 0)
            {
                return;
            }

            Cursor.Current = Cursors.WaitCursor;

            // Create MySQL connection
            using MySqlConnection conn = Database.NewConnection();
            try
            {
                // Open the connection
                conn.Open();

                string username;
                bool credential = false;
                CredUIPromptForWindowsCredentialsReturnCode returnCode;
                while (true)
                {
                    // Verifies user credentials
                    username = null;
                    credential = GetCredentialsVistaAndUp(Database.Domain, out username, out returnCode);
                    Application.DoEvents();

                    if (returnCode == CredUIPromptForWindowsCredentialsReturnCode.Canceled)
                    {
                        break;
                    }

                    if (!credential)
                    {
                        MessageBox.Show("Usuário ou senha incoretos!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        continue;
                    }

                    bool success = false;

                    for (int i = 0; i < itensEmprestadosBox.SelectedItems.Count; i++)
                    {
                        // Retrieves each of the selected items
                        var ie = ItemEmprestado.Parse(itensEmprestadosBox.SelectedItems[i].ToString());

                        // Verifica se o usuario autenticado foi o que retirou o item
                        //if (userName.CompareTo(usuario) == 0)
                        //{
                        // Adds a new emprestimo
                        success = EmprestimosRepository.Return(conn, username, ie);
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

                    break;
                }

                RequestDataFetch();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Houve algum problema durante a devolução do ítem.\n" + ex.Message, "Falha", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Houve algum erro no processo da devolução.\n" + ex.Message, "Falha", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            Cursor.Current = Cursors.Default;
        }

        // Os métodos abaixo fazem parte do processo de autenticação do usuario.
        internal static bool GetCredentialsVistaAndUp(string domain, out string username, out CredUIPromptForWindowsCredentialsReturnCode returnCode)
        {
            if (string.IsNullOrWhiteSpace(domain) && !AdDomain.CheckDomain(ref domain))
            {
                MessageBox.Show("Not in a AD domain.");
                username = string.Empty;
                returnCode = CredUIPromptForWindowsCredentialsReturnCode.Canceled;
                return false;
            }

            CREDUI_INFO credui = new CREDUI_INFO();
            credui.pszCaptionText = "Autenticação";
            credui.pszMessageText = $"Por favor, entre com usuário e senha para {domain}.";
            credui.cbSize = Marshal.SizeOf(credui);
            uint authPackage = 0;
            IntPtr outCredBuffer = new IntPtr();
            uint outCredSize;
            bool save = false;
            var result = CredUIPromptForWindowsCredentials(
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

            var usernameBuf = new StringBuilder(100);
            var passwordBuf = new StringBuilder(100);
            var domainBuf = new StringBuilder(100);

            // Verifies the credentials
            bool valid = false;
            username = null;

            int maxUserName = 100;
            int maxDomain = 100;
            int maxPassword = 100;
            //if (result == 0)
            {
                if (CredUnPackAuthenticationBuffer(
                    0,
                    outCredBuffer,
                    outCredSize,
                    usernameBuf,
                    ref maxUserName,
                    domainBuf,
                    ref maxDomain,
                    passwordBuf,
                    ref maxPassword
                    )
                    )
                {
                    //TODO: ms documentation says we should call this but i can't get it to work
                    //SecureZeroMem(outCredBuffer, outCredSize);

                    // Verifies the credentials
                    using (PrincipalContext domainContext = new(ContextType.Domain, domain))
                    {
                        valid = domainContext.ValidateCredentials(
                            usernameBuf.ToString(),
                            passwordBuf.ToString(),
                            ContextOptions.Negotiate
                            );
                    }

                    // Clear the memory allocated by CredUIPromptForWindowsCredentials 
                    CoTaskMemFree(outCredBuffer);
                    /*networkCredential = new NetworkCredential()
					{
						UserName = usernameBuf.ToString(),
						Password = passwordBuf.ToString(),
						Domain = domainBuf.ToString()
					};*/
                    username = usernameBuf.ToString();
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
            itensLivresBox.SelectedItems.Clear();
        }

        /* Get the Temprestimos from the given Matricula */
        private void txtMatricula_TextChanged(object sender, EventArgs e)
        {
            string matricula = txtMatricula.Text.Trim();
            if (matricula.Length > 0)
            {
                itensEmprestadosBox.ClearSelected();
                for (int i = 0; i < itensEmprestadosBox.Items.Count; i++)
                {
                    if (itensEmprestadosBox.Items[i].ToString().Contains(matricula))
                    {
                        itensEmprestadosBox.SetSelected(i, true);
                    }
                }
            }
            else
            {
                itensEmprestadosBox.ClearSelected();
            }
        }

        /* Pesquisa o nome completo e a OU de um usuário */
        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            string usuario = txtPesqUsuario.Text;

            if (!string.IsNullOrWhiteSpace(usuario))
            {
                // Get user parent OU
                GetDomainUserInfo(usuario, out string displayName, out string userLastOU);
                MessageBox.Show(
                    $"USUÁRIO: {usuario}\n" +
                    $"NOME: {displayName}\n" +
                    $"SETOR / CURSO: {userLastOU}",
                    "Dados do usuário",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                    );
            }

            Cursor.Current = Cursors.Default;
        }


        /* Busca o nome e a OU do usuário */
        private void GetDomainUserInfo(string username, out string displayName, out string userLastOU)
        {
            displayName = "";
            userLastOU = "";

            string domainName = string.Empty;

            if (!string.IsNullOrWhiteSpace(Database.Domain))
            {
                // TODO: Check if domain exists
                domainName = Database.Domain;
            }
            else if (!AdDomain.CheckDomain(ref domainName))
            {
                MessageBox.Show("Not in a AD domain.");
                return;
            }

            // TODO: Allow ContextType.Machine?

            // Get user user info
            using PrincipalContext domainContext = new(ContextType.Domain, domainName);

            try
            {
                // Retreive a user
                UserPrincipal user = UserPrincipal.FindByIdentity(domainContext, username.ToString());
                if (user != null)
                {
                    // Retreive the container
                    DirectoryEntry deUser = user.GetUnderlyingObject() as DirectoryEntry;
                    DirectoryEntry deUserContainer = deUser.Parent;
                    string[] ouList = deUserContainer.Properties["distinguishedName"].Value.ToString().Split(',');
                    displayName = deUser.Properties["DisplayName"].Value.ToString();
                    userLastOU = ouList.Length > 0 ? ouList[0].Replace("OU=", "") : "NAO ENCONTRADO";
                }
                else
                {
                    MessageBox.Show("Nenhum usuário encontrado.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Houve algum erro ao pesquisar o usuário.\n" + ex.Message, "Falha", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            AbrirJanelaSobre();
        }

        private void groupBox1_Enter(object sender, EventArgs e) { }

        private void groupBox1_Enter_1(object sender, EventArgs e) { }
        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void frmMain_Load(object sender, EventArgs e) { }

        private void opçõesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void hIstóricoToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void itensToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void cadastroDeItensToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirJanelaItem();
        }

        private void AbrirJanelaHistorico()
        {
            Form fornHistInstance = new frmHistory();
            fornHistInstance.Show();
        }

        private void AbrirJanelaTiposItem()
        {
            Form formTiposItemInstance = new frmTiposItem();
            formTiposItemInstance.Show();
        }

        private void AbrirJanelaItem()
        {
            Form formItensInstance = new frmItens();
            formItensInstance.Show();
        }

        private void AbrirJanelaSobre()
        {
            var aboutView = new AboutView();
            aboutView.Show();
        }

        private void FecharAplicacao()
        {
            this.Close();
        }

        private void tiposDeItemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirJanelaTiposItem();
        }

        private void históricoToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            AbrirJanelaHistorico();
        }

        private void sobreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirJanelaSobre();
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FecharAplicacao();
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }

    internal class ItemLivre
    {
        public string Id { get; private set; }
        public string Descricao { get; private set; }

        private ItemLivre() { }

        internal static ItemLivre Parse(string s)
        {
            string[] item = s.Split('|');
            return new ItemLivre
            {
                Id = item[0].Trim(),
                Descricao = item[1].Trim()
            };
        }

        internal static string Stringify(ItemLivre i)
        {
            return $"{i.Id} | {i.Descricao}";
        }
    }

    internal class ItemEmprestado
    {
        public string ItemId { get; private set; }
        public string ItemDescricao { get; private set; }
        public string CodPessoa { get; private set; }

        private ItemEmprestado() { }

        internal static ItemEmprestado Parse(string s)
        {
            string[] item = s.Split('|');
            return new ItemEmprestado
            {
                ItemId = item[0].Trim(),
                ItemDescricao = item[1].Trim(),
                CodPessoa = item[2].Trim()
            };
        }

        internal static string Stringify(ItemEmprestado i)
        {
            return $"{i.ItemId} | {i.ItemDescricao} | {i.CodPessoa}";
        }
    }
}
