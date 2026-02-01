namespace Emprestimos
{
	partial class frmTiposItem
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTiposItem));
            dgvTiposItem = new System.Windows.Forms.DataGridView();
            id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            descricao = new System.Windows.Forms.DataGridViewTextBoxColumn();
            btnRefresh = new System.Windows.Forms.Button();
            btnUpdate = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)dgvTiposItem).BeginInit();
            SuspendLayout();
            // 
            // dgvTiposItem
            // 
            dgvTiposItem.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvTiposItem.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTiposItem.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { id, descricao });
            dgvTiposItem.Location = new System.Drawing.Point(14, 14);
            dgvTiposItem.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            dgvTiposItem.Name = "dgvTiposItem";
            dgvTiposItem.Size = new System.Drawing.Size(356, 342);
            dgvTiposItem.TabIndex = 0;
            dgvTiposItem.CellContentClick += dgvTiposItem_CellContentClick;
            // 
            // id
            // 
            id.DataPropertyName = "id";
            id.HeaderText = "Código";
            id.MinimumWidth = 50;
            id.Name = "id";
            id.ReadOnly = true;
            id.Width = 65;
            // 
            // descricao
            // 
            descricao.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            descricao.DataPropertyName = "descricao";
            descricao.HeaderText = "Descrição";
            descricao.MinimumWidth = 20;
            descricao.Name = "descricao";
            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnRefresh.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnRefresh.Location = new System.Drawing.Point(14, 362);
            btnRefresh.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new System.Drawing.Size(134, 36);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "Recarregar";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            btnUpdate.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnUpdate.Location = new System.Drawing.Point(243, 362);
            btnUpdate.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new System.Drawing.Size(127, 36);
            btnUpdate.TabIndex = 2;
            btnUpdate.Text = "Salvar";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // frmTiposItem
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(384, 412);
            Controls.Add(btnUpdate);
            Controls.Add(btnRefresh);
            Controls.Add(dgvTiposItem);
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            Name = "frmTiposItem";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Tipos de Item";
            Load += frmTiposItem_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTiposItem).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvTiposItem;
		private System.Windows.Forms.Button btnRefresh;
		private System.Windows.Forms.Button btnUpdate;
		private System.Windows.Forms.DataGridViewTextBoxColumn id;
		private System.Windows.Forms.DataGridViewTextBoxColumn descricao;
	}
}