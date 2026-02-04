namespace Emprestimos
{
	partial class frmMain
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            itensLivresBox = new System.Windows.Forms.ListBox();
            loggedLabel = new System.Windows.Forms.Label();
            btnAddFree = new System.Windows.Forms.Button();
            btnDelFree = new System.Windows.Forms.Button();
            itensEmprestadosBox = new System.Windows.Forms.ListBox();
            freeLabel = new System.Windows.Forms.Label();
            txtBarcode = new System.Windows.Forms.TextBox();
            txtMatricula = new System.Windows.Forms.TextBox();
            btnEmprestarObs = new System.Windows.Forms.Button();
            gpbPesqUsuario = new System.Windows.Forms.GroupBox();
            btnPesquisar = new System.Windows.Forms.Button();
            txtPesqUsuario = new System.Windows.Forms.TextBox();
            tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            groupBox2 = new System.Windows.Forms.GroupBox();
            groupBox1 = new System.Windows.Forms.GroupBox();
            menuStrip1 = new System.Windows.Forms.MenuStrip();
            opçõesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            sobreToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            sairToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            itensToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            cadastroDeItensToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            tiposDeItemToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            históricoToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            panel1 = new System.Windows.Forms.Panel();
            panel2 = new System.Windows.Forms.Panel();
            gpbPesqUsuario.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            menuStrip1.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // itensLivresBox
            // 
            itensLivresBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            itensLivresBox.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            itensLivresBox.FormattingEnabled = true;
            itensLivresBox.ItemHeight = 19;
            itensLivresBox.Location = new System.Drawing.Point(4, 34);
            itensLivresBox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            itensLivresBox.Name = "itensLivresBox";
            itensLivresBox.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            itensLivresBox.Size = new System.Drawing.Size(334, 479);
            itensLivresBox.TabIndex = 1;
            itensLivresBox.SelectedIndexChanged += itemBox_SelectedIndexChanged;
            // 
            // loggedLabel
            // 
            loggedLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            loggedLabel.AutoSize = true;
            loggedLabel.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            loggedLabel.Location = new System.Drawing.Point(4, 0);
            loggedLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            loggedLabel.Name = "loggedLabel";
            loggedLabel.Size = new System.Drawing.Size(334, 31);
            loggedLabel.TabIndex = 6;
            loggedLabel.Text = "Itens Livres";
            loggedLabel.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // btnAddFree
            // 
            btnAddFree.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            btnAddFree.BackColor = System.Drawing.Color.FromArgb(255, 128, 128);
            btnAddFree.Font = new System.Drawing.Font("Arial Black", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnAddFree.Location = new System.Drawing.Point(4, 3);
            btnAddFree.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnAddFree.MinimumSize = new System.Drawing.Size(126, 72);
            btnAddFree.Name = "btnAddFree";
            btnAddFree.Size = new System.Drawing.Size(328, 159);
            btnAddFree.TabIndex = 2;
            btnAddFree.Text = "Emprestar >>";
            btnAddFree.UseVisualStyleBackColor = false;
            btnAddFree.Click += btnAddFree_Click;
            // 
            // btnDelFree
            // 
            btnDelFree.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            btnDelFree.BackColor = System.Drawing.Color.FromArgb(128, 255, 128);
            btnDelFree.Font = new System.Drawing.Font("Arial Black", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnDelFree.Location = new System.Drawing.Point(4, 333);
            btnDelFree.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnDelFree.MinimumSize = new System.Drawing.Size(126, 72);
            btnDelFree.Name = "btnDelFree";
            btnDelFree.Size = new System.Drawing.Size(328, 161);
            btnDelFree.TabIndex = 4;
            btnDelFree.Text = "<<  Devolver ";
            btnDelFree.UseVisualStyleBackColor = false;
            btnDelFree.Click += btnDelFree_Click;
            // 
            // itensEmprestadosBox
            // 
            itensEmprestadosBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            itensEmprestadosBox.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            itensEmprestadosBox.FormattingEnabled = true;
            itensEmprestadosBox.ItemHeight = 19;
            itensEmprestadosBox.Location = new System.Drawing.Point(688, 34);
            itensEmprestadosBox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            itensEmprestadosBox.Name = "itensEmprestadosBox";
            itensEmprestadosBox.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            itensEmprestadosBox.Size = new System.Drawing.Size(334, 479);
            itensEmprestadosBox.TabIndex = 3;
            itensEmprestadosBox.SelectedIndexChanged += emprestimoBox_SelectedIndexChanged;
            // 
            // freeLabel
            // 
            freeLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            freeLabel.AutoSize = true;
            freeLabel.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            freeLabel.Location = new System.Drawing.Point(688, 0);
            freeLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            freeLabel.Name = "freeLabel";
            freeLabel.Size = new System.Drawing.Size(334, 31);
            freeLabel.TabIndex = 11;
            freeLabel.Text = "Itens Emprestados";
            freeLabel.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtBarcode
            // 
            txtBarcode.Dock = System.Windows.Forms.DockStyle.Fill;
            txtBarcode.Enabled = false;
            txtBarcode.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtBarcode.Location = new System.Drawing.Point(3, 19);
            txtBarcode.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            txtBarcode.Name = "txtBarcode";
            txtBarcode.Size = new System.Drawing.Size(330, 26);
            txtBarcode.TabIndex = 5;
            txtBarcode.MouseClick += txtBarcode_MouseClick;
            txtBarcode.TextChanged += txtBarcode_TextChanged;
            txtBarcode.KeyDown += txtBarcode_KeyDown;
            // 
            // txtMatricula
            // 
            txtMatricula.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            txtMatricula.Enabled = false;
            txtMatricula.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtMatricula.Location = new System.Drawing.Point(53, 38);
            txtMatricula.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            txtMatricula.Name = "txtMatricula";
            txtMatricula.Size = new System.Drawing.Size(248, 26);
            txtMatricula.TabIndex = 6;
            txtMatricula.TextChanged += txtMatricula_TextChanged;
            // 
            // btnEmprestarObs
            // 
            btnEmprestarObs.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            btnEmprestarObs.BackColor = System.Drawing.Color.FromArgb(255, 128, 128);
            btnEmprestarObs.Font = new System.Drawing.Font("Arial Black", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnEmprestarObs.Location = new System.Drawing.Point(4, 168);
            btnEmprestarObs.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnEmprestarObs.MinimumSize = new System.Drawing.Size(126, 72);
            btnEmprestarObs.Name = "btnEmprestarObs";
            btnEmprestarObs.Size = new System.Drawing.Size(328, 159);
            btnEmprestarObs.TabIndex = 27;
            btnEmprestarObs.Text = "Emprestar por outro >>";
            btnEmprestarObs.UseVisualStyleBackColor = false;
            btnEmprestarObs.Click += btnEmprestarObs_Click;
            // 
            // gpbPesqUsuario
            // 
            gpbPesqUsuario.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            gpbPesqUsuario.Controls.Add(btnPesquisar);
            gpbPesqUsuario.Controls.Add(txtPesqUsuario);
            gpbPesqUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gpbPesqUsuario.Location = new System.Drawing.Point(1030, 34);
            gpbPesqUsuario.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            gpbPesqUsuario.Name = "gpbPesqUsuario";
            gpbPesqUsuario.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            gpbPesqUsuario.Size = new System.Drawing.Size(337, 497);
            gpbPesqUsuario.TabIndex = 28;
            gpbPesqUsuario.TabStop = false;
            gpbPesqUsuario.Text = "Pesquisar usuário";
            // 
            // btnPesquisar
            // 
            btnPesquisar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            btnPesquisar.BackColor = System.Drawing.Color.PaleTurquoise;
            btnPesquisar.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnPesquisar.Location = new System.Drawing.Point(7, 70);
            btnPesquisar.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnPesquisar.Name = "btnPesquisar";
            btnPesquisar.Size = new System.Drawing.Size(323, 333);
            btnPesquisar.TabIndex = 10;
            btnPesquisar.Text = "Pesquisar";
            btnPesquisar.UseVisualStyleBackColor = false;
            btnPesquisar.Click += btnPesquisar_Click;
            // 
            // txtPesqUsuario
            // 
            txtPesqUsuario.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtPesqUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            txtPesqUsuario.Location = new System.Drawing.Point(7, 33);
            txtPesqUsuario.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            txtPesqUsuario.Name = "txtPesqUsuario";
            txtPesqUsuario.Size = new System.Drawing.Size(323, 26);
            txtPesqUsuario.TabIndex = 0;
            txtPesqUsuario.KeyDown += txtPesqUsuario_KeyDown;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.AutoScroll = true;
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            tableLayoutPanel1.Controls.Add(tableLayoutPanel3, 1, 1);
            tableLayoutPanel1.Controls.Add(groupBox2, 0, 2);
            tableLayoutPanel1.Controls.Add(freeLabel, 2, 0);
            tableLayoutPanel1.Controls.Add(loggedLabel, 0, 0);
            tableLayoutPanel1.Controls.Add(itensEmprestadosBox, 2, 1);
            tableLayoutPanel1.Controls.Add(itensLivresBox, 0, 1);
            tableLayoutPanel1.Controls.Add(groupBox1, 2, 2);
            tableLayoutPanel1.Controls.Add(gpbPesqUsuario, 3, 1);
            tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 5F));
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 80F));
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 15F));
            tableLayoutPanel1.Size = new System.Drawing.Size(1371, 629);
            tableLayoutPanel1.TabIndex = 30;
            tableLayoutPanel1.Paint += tableLayoutPanel1_Paint;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            tableLayoutPanel3.ColumnCount = 1;
            tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            tableLayoutPanel3.Controls.Add(btnDelFree, 0, 2);
            tableLayoutPanel3.Controls.Add(btnEmprestarObs, 0, 1);
            tableLayoutPanel3.Controls.Add(btnAddFree, 0, 0);
            tableLayoutPanel3.Location = new System.Drawing.Point(345, 34);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 3;
            tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            tableLayoutPanel3.Size = new System.Drawing.Size(336, 497);
            tableLayoutPanel3.TabIndex = 31;
            // 
            // groupBox2
            // 
            groupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            groupBox2.Controls.Add(txtBarcode);
            groupBox2.Location = new System.Drawing.Point(3, 537);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new System.Drawing.Size(336, 89);
            groupBox2.TabIndex = 33;
            groupBox2.TabStop = false;
            groupBox2.Text = "Filtragem";
            // 
            // groupBox1
            // 
            groupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            groupBox1.Controls.Add(txtMatricula);
            groupBox1.Location = new System.Drawing.Point(687, 537);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new System.Drawing.Size(336, 89);
            groupBox1.TabIndex = 32;
            groupBox1.TabStop = false;
            groupBox1.Text = "Filtragem";
            groupBox1.Enter += groupBox1_Enter_1;
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = System.Drawing.Color.White;
            menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { opçõesToolStripMenuItem, itensToolStripMenuItem });
            menuStrip1.Location = new System.Drawing.Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new System.Drawing.Size(1381, 24);
            menuStrip1.TabIndex = 32;
            menuStrip1.Text = "menuStrip1";
            menuStrip1.ItemClicked += menuStrip1_ItemClicked;
            // 
            // opçõesToolStripMenuItem
            // 
            opçõesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { sobreToolStripMenuItem, sairToolStripMenuItem });
            opçõesToolStripMenuItem.Name = "opçõesToolStripMenuItem";
            opçõesToolStripMenuItem.Size = new System.Drawing.Size(50, 20);
            opçõesToolStripMenuItem.Text = "Menu";
            opçõesToolStripMenuItem.Click += opçõesToolStripMenuItem_Click;
            // 
            // sobreToolStripMenuItem
            // 
            sobreToolStripMenuItem.Name = "sobreToolStripMenuItem";
            sobreToolStripMenuItem.Size = new System.Drawing.Size(104, 22);
            sobreToolStripMenuItem.Text = "Sobre";
            sobreToolStripMenuItem.Click += sobreToolStripMenuItem_Click;
            // 
            // sairToolStripMenuItem
            // 
            sairToolStripMenuItem.Name = "sairToolStripMenuItem";
            sairToolStripMenuItem.Size = new System.Drawing.Size(104, 22);
            sairToolStripMenuItem.Text = "Sair";
            sairToolStripMenuItem.Click += sairToolStripMenuItem_Click;
            // 
            // itensToolStripMenuItem
            // 
            itensToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { cadastroDeItensToolStripMenuItem, tiposDeItemToolStripMenuItem, históricoToolStripMenuItem1 });
            itensToolStripMenuItem.Name = "itensToolStripMenuItem";
            itensToolStripMenuItem.Size = new System.Drawing.Size(75, 20);
            itensToolStripMenuItem.Text = "Operações";
            itensToolStripMenuItem.Click += itensToolStripMenuItem_Click;
            // 
            // cadastroDeItensToolStripMenuItem
            // 
            cadastroDeItensToolStripMenuItem.Name = "cadastroDeItensToolStripMenuItem";
            cadastroDeItensToolStripMenuItem.Size = new System.Drawing.Size(145, 22);
            cadastroDeItensToolStripMenuItem.Text = "Itens";
            cadastroDeItensToolStripMenuItem.Click += cadastroDeItensToolStripMenuItem_Click;
            // 
            // tiposDeItemToolStripMenuItem
            // 
            tiposDeItemToolStripMenuItem.Name = "tiposDeItemToolStripMenuItem";
            tiposDeItemToolStripMenuItem.Size = new System.Drawing.Size(145, 22);
            tiposDeItemToolStripMenuItem.Text = "Tipos de item";
            tiposDeItemToolStripMenuItem.Click += tiposDeItemToolStripMenuItem_Click;
            // 
            // históricoToolStripMenuItem1
            // 
            históricoToolStripMenuItem1.Name = "históricoToolStripMenuItem1";
            históricoToolStripMenuItem1.Size = new System.Drawing.Size(145, 22);
            históricoToolStripMenuItem1.Text = "Histórico";
            históricoToolStripMenuItem1.Click += históricoToolStripMenuItem1_Click;
            // 
            // panel1
            // 
            panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            panel1.Controls.Add(tableLayoutPanel1);
            panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            panel1.Location = new System.Drawing.Point(4, 4);
            panel1.Margin = new System.Windows.Forms.Padding(0);
            panel1.Name = "panel1";
            panel1.Size = new System.Drawing.Size(1373, 631);
            panel1.TabIndex = 33;
            // 
            // panel2
            // 
            panel2.Controls.Add(panel1);
            panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            panel2.Location = new System.Drawing.Point(0, 24);
            panel2.Name = "panel2";
            panel2.Padding = new System.Windows.Forms.Padding(4);
            panel2.Size = new System.Drawing.Size(1381, 639);
            panel2.TabIndex = 34;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1381, 663);
            Controls.Add(panel2);
            Controls.Add(menuStrip1);
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            KeyPreview = true;
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            Name = "frmMain";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Empréstimos";
            FormClosing += frmMain_FormClosing;
            Load += frmMain_Load;
            gpbPesqUsuario.ResumeLayout(false);
            gpbPesqUsuario.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            tableLayoutPanel3.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnFormTiposItem;
		private System.Windows.Forms.Button btnFormItens;
		private System.Windows.Forms.ListBox itensLivresBox;
		private System.Windows.Forms.Label loggedLabel;
		private System.Windows.Forms.Button btnAddFree;
		private System.Windows.Forms.Button btnDelFree;
		private System.Windows.Forms.ListBox itensEmprestadosBox;
		private System.Windows.Forms.Label freeLabel;
		private System.Windows.Forms.Button btnFormHistory;
		private System.Windows.Forms.TextBox txtBarcode;
		private System.Windows.Forms.TextBox txtMatricula;
		private System.Windows.Forms.Button btnEmprestarObs;
		private System.Windows.Forms.GroupBox gpbPesqUsuario;
		private System.Windows.Forms.Button btnPesquisar;
		private System.Windows.Forms.TextBox txtPesqUsuario;
        private System.Windows.Forms.Button btnAbout;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem opçõesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sairToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem históricoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sobreToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem itensToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cadastroDeItensToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tiposDeItemToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem históricoToolStripMenuItem1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
    }
}

