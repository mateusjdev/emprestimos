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
            btnFormTiposItem = new System.Windows.Forms.Button();
            btnFormItens = new System.Windows.Forms.Button();
            itemBox = new System.Windows.Forms.ListBox();
            loggedLabel = new System.Windows.Forms.Label();
            btnAddFree = new System.Windows.Forms.Button();
            btnDelFree = new System.Windows.Forms.Button();
            emprestimoBox = new System.Windows.Forms.ListBox();
            freeLabel = new System.Windows.Forms.Label();
            lblDeveloper = new System.Windows.Forms.Label();
            btnFormHistory = new System.Windows.Forms.Button();
            txtBarcode = new System.Windows.Forms.TextBox();
            lblBarcode = new System.Windows.Forms.Label();
            txtMatricula = new System.Windows.Forms.TextBox();
            label1 = new System.Windows.Forms.Label();
            btnEmprestarObs = new System.Windows.Forms.Button();
            gpbPesqUsuario = new System.Windows.Forms.GroupBox();
            btnPesquisar = new System.Windows.Forms.Button();
            txtPesqUsuario = new System.Windows.Forms.TextBox();
            gpbPesqUsuario.SuspendLayout();
            SuspendLayout();
            // 
            // btnFormTiposItem
            // 
            btnFormTiposItem.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnFormTiposItem.BackColor = System.Drawing.Color.PaleTurquoise;
            btnFormTiposItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnFormTiposItem.Location = new System.Drawing.Point(1177, 31);
            btnFormTiposItem.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnFormTiposItem.Name = "btnFormTiposItem";
            btnFormTiposItem.Size = new System.Drawing.Size(190, 84);
            btnFormTiposItem.TabIndex = 7;
            btnFormTiposItem.Text = "Tipos de Item";
            btnFormTiposItem.UseVisualStyleBackColor = false;
            btnFormTiposItem.Click += btnFormTiposItem_Click;
            // 
            // btnFormItens
            // 
            btnFormItens.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnFormItens.BackColor = System.Drawing.Color.PaleTurquoise;
            btnFormItens.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnFormItens.Location = new System.Drawing.Point(1177, 132);
            btnFormItens.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnFormItens.Name = "btnFormItens";
            btnFormItens.Size = new System.Drawing.Size(190, 84);
            btnFormItens.TabIndex = 8;
            btnFormItens.Text = "Itens";
            btnFormItens.UseVisualStyleBackColor = false;
            btnFormItens.Click += btnFormItens_Click;
            // 
            // itemBox
            // 
            itemBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            itemBox.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            itemBox.FormattingEnabled = true;
            itemBox.ItemHeight = 19;
            itemBox.Location = new System.Drawing.Point(14, 31);
            itemBox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            itemBox.MinimumSize = new System.Drawing.Size(333, 730);
            itemBox.Name = "itemBox";
            itemBox.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            itemBox.Size = new System.Drawing.Size(376, 726);
            itemBox.TabIndex = 1;
            itemBox.SelectedIndexChanged += itemBox_SelectedIndexChanged;
            // 
            // loggedLabel
            // 
            loggedLabel.AutoSize = true;
            loggedLabel.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            loggedLabel.Location = new System.Drawing.Point(10, 7);
            loggedLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            loggedLabel.Name = "loggedLabel";
            loggedLabel.Size = new System.Drawing.Size(92, 18);
            loggedLabel.TabIndex = 6;
            loggedLabel.Text = "Itens Livres";
            // 
            // btnAddFree
            // 
            btnAddFree.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            btnAddFree.BackColor = System.Drawing.Color.FromArgb(255, 128, 128);
            btnAddFree.Font = new System.Drawing.Font("Arial Black", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnAddFree.Location = new System.Drawing.Point(410, 77);
            btnAddFree.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnAddFree.MinimumSize = new System.Drawing.Size(126, 72);
            btnAddFree.Name = "btnAddFree";
            btnAddFree.Size = new System.Drawing.Size(222, 72);
            btnAddFree.TabIndex = 2;
            btnAddFree.Text = "Emprestar >>";
            btnAddFree.UseVisualStyleBackColor = false;
            btnAddFree.Click += btnAddFree_Click;
            // 
            // btnDelFree
            // 
            btnDelFree.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            btnDelFree.BackColor = System.Drawing.Color.FromArgb(128, 255, 128);
            btnDelFree.Font = new System.Drawing.Font("Arial Black", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnDelFree.Location = new System.Drawing.Point(410, 327);
            btnDelFree.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnDelFree.MinimumSize = new System.Drawing.Size(126, 72);
            btnDelFree.Name = "btnDelFree";
            btnDelFree.Size = new System.Drawing.Size(222, 72);
            btnDelFree.TabIndex = 4;
            btnDelFree.Text = "<<  Devolver ";
            btnDelFree.UseVisualStyleBackColor = false;
            btnDelFree.Click += btnDelFree_Click;
            // 
            // emprestimoBox
            // 
            emprestimoBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            emprestimoBox.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            emprestimoBox.FormattingEnabled = true;
            emprestimoBox.ItemHeight = 19;
            emprestimoBox.Location = new System.Drawing.Point(653, 31);
            emprestimoBox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            emprestimoBox.MinimumSize = new System.Drawing.Size(332, 651);
            emprestimoBox.Name = "emprestimoBox";
            emprestimoBox.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            emprestimoBox.Size = new System.Drawing.Size(499, 650);
            emprestimoBox.TabIndex = 3;
            emprestimoBox.SelectedIndexChanged += emprestimoBox_SelectedIndexChanged;
            // 
            // freeLabel
            // 
            freeLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            freeLabel.AutoSize = true;
            freeLabel.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            freeLabel.Location = new System.Drawing.Point(650, 7);
            freeLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            freeLabel.Name = "freeLabel";
            freeLabel.Size = new System.Drawing.Size(140, 18);
            freeLabel.TabIndex = 11;
            freeLabel.Text = "Itens Emprestados";
            // 
            // lblDeveloper
            // 
            lblDeveloper.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            lblDeveloper.AutoSize = true;
            lblDeveloper.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblDeveloper.ForeColor = System.Drawing.Color.FromArgb(0, 0, 64);
            lblDeveloper.Location = new System.Drawing.Point(1107, 758);
            lblDeveloper.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblDeveloper.Name = "lblDeveloper";
            lblDeveloper.Size = new System.Drawing.Size(77, 15);
            lblDeveloper.TabIndex = 22;
            lblDeveloper.Text = "lblDeveloper";
            lblDeveloper.DoubleClick += lblDeveloper_DoubleClick;
            // 
            // btnFormHistory
            // 
            btnFormHistory.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnFormHistory.BackColor = System.Drawing.Color.PaleTurquoise;
            btnFormHistory.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnFormHistory.Location = new System.Drawing.Point(1177, 231);
            btnFormHistory.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnFormHistory.Name = "btnFormHistory";
            btnFormHistory.Size = new System.Drawing.Size(190, 84);
            btnFormHistory.TabIndex = 9;
            btnFormHistory.Text = "Histórico";
            btnFormHistory.UseVisualStyleBackColor = false;
            btnFormHistory.Click += btnFormHistory_Click;
            // 
            // txtBarcode
            // 
            txtBarcode.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            txtBarcode.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtBarcode.Location = new System.Drawing.Point(14, 785);
            txtBarcode.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            txtBarcode.Name = "txtBarcode";
            txtBarcode.Size = new System.Drawing.Size(259, 26);
            txtBarcode.TabIndex = 5;
            txtBarcode.MouseClick += txtBarcode_MouseClick;
            txtBarcode.TextChanged += txtBarcode_TextChanged;
            txtBarcode.KeyDown += txtBarcode_KeyDown;
            // 
            // lblBarcode
            // 
            lblBarcode.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            lblBarcode.AutoSize = true;
            lblBarcode.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblBarcode.ForeColor = System.Drawing.Color.Red;
            lblBarcode.Location = new System.Drawing.Point(281, 786);
            lblBarcode.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblBarcode.Name = "lblBarcode";
            lblBarcode.Size = new System.Drawing.Size(94, 20);
            lblBarcode.TabIndex = 24;
            lblBarcode.Text = "lblBarcode";
            lblBarcode.Click += lblBarcode_Click;
            // 
            // txtMatricula
            // 
            txtMatricula.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            txtMatricula.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtMatricula.Location = new System.Drawing.Point(904, 705);
            txtMatricula.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            txtMatricula.Name = "txtMatricula";
            txtMatricula.Size = new System.Drawing.Size(248, 26);
            txtMatricula.TabIndex = 6;
            txtMatricula.TextChanged += txtMatricula_TextChanged;
            // 
            // label1
            // 
            label1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            label1.Location = new System.Drawing.Point(811, 708);
            label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(74, 18);
            label1.TabIndex = 26;
            label1.Text = "Filtragem";
            // 
            // btnEmprestarObs
            // 
            btnEmprestarObs.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            btnEmprestarObs.BackColor = System.Drawing.Color.FromArgb(255, 128, 128);
            btnEmprestarObs.Font = new System.Drawing.Font("Arial Black", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnEmprestarObs.Location = new System.Drawing.Point(410, 185);
            btnEmprestarObs.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnEmprestarObs.MinimumSize = new System.Drawing.Size(126, 72);
            btnEmprestarObs.Name = "btnEmprestarObs";
            btnEmprestarObs.Size = new System.Drawing.Size(222, 72);
            btnEmprestarObs.TabIndex = 27;
            btnEmprestarObs.Text = "Emprestar por outro >>";
            btnEmprestarObs.UseVisualStyleBackColor = false;
            btnEmprestarObs.Click += btnEmprestarObs_Click;
            // 
            // gpbPesqUsuario
            // 
            gpbPesqUsuario.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            gpbPesqUsuario.Controls.Add(btnPesquisar);
            gpbPesqUsuario.Controls.Add(txtPesqUsuario);
            gpbPesqUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            gpbPesqUsuario.Location = new System.Drawing.Point(1177, 337);
            gpbPesqUsuario.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            gpbPesqUsuario.Name = "gpbPesqUsuario";
            gpbPesqUsuario.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            gpbPesqUsuario.Size = new System.Drawing.Size(190, 134);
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
            btnPesquisar.Size = new System.Drawing.Size(176, 57);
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
            txtPesqUsuario.Size = new System.Drawing.Size(176, 26);
            txtPesqUsuario.TabIndex = 0;
            txtPesqUsuario.KeyDown += txtPesqUsuario_KeyDown;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1381, 833);
            Controls.Add(gpbPesqUsuario);
            Controls.Add(btnEmprestarObs);
            Controls.Add(label1);
            Controls.Add(txtMatricula);
            Controls.Add(lblBarcode);
            Controls.Add(txtBarcode);
            Controls.Add(btnFormHistory);
            Controls.Add(lblDeveloper);
            Controls.Add(itemBox);
            Controls.Add(loggedLabel);
            Controls.Add(btnAddFree);
            Controls.Add(btnDelFree);
            Controls.Add(emprestimoBox);
            Controls.Add(freeLabel);
            Controls.Add(btnFormItens);
            Controls.Add(btnFormTiposItem);
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            KeyPreview = true;
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            Name = "frmMain";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Empréstimos";
            FormClosing += frmMain_FormClosing;
            gpbPesqUsuario.ResumeLayout(false);
            gpbPesqUsuario.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnFormTiposItem;
		private System.Windows.Forms.Button btnFormItens;
		private System.Windows.Forms.ListBox itemBox;
		private System.Windows.Forms.Label loggedLabel;
		private System.Windows.Forms.Button btnAddFree;
		private System.Windows.Forms.Button btnDelFree;
		private System.Windows.Forms.ListBox emprestimoBox;
		private System.Windows.Forms.Label freeLabel;
		private System.Windows.Forms.Label lblDeveloper;
		private System.Windows.Forms.Button btnFormHistory;
		private System.Windows.Forms.TextBox txtBarcode;
		private System.Windows.Forms.Label lblBarcode;
		private System.Windows.Forms.TextBox txtMatricula;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Button btnEmprestarObs;
		private System.Windows.Forms.GroupBox gpbPesqUsuario;
		private System.Windows.Forms.Button btnPesquisar;
		private System.Windows.Forms.TextBox txtPesqUsuario;
	}
}

