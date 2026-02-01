namespace Emprestimos
{
	partial class frmHistory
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmHistory));
            dtp2 = new System.Windows.Forms.DateTimePicker();
            dtp1 = new System.Windows.Forms.DateTimePicker();
            datagridHist = new System.Windows.Forms.DataGridView();
            label1 = new System.Windows.Forms.Label();
            txtUser = new System.Windows.Forms.TextBox();
            lblData = new System.Windows.Forms.Label();
            lblUser = new System.Windows.Forms.Label();
            txtItem = new System.Windows.Forms.TextBox();
            lblItem = new System.Windows.Forms.Label();
            txtObservacao = new System.Windows.Forms.TextBox();
            lblObservacao = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)datagridHist).BeginInit();
            SuspendLayout();
            // 
            // dtp2
            // 
            dtp2.CalendarFont = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            dtp2.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            dtp2.Location = new System.Drawing.Point(400, 54);
            dtp2.Margin = new System.Windows.Forms.Padding(4);
            dtp2.Name = "dtp2";
            dtp2.Size = new System.Drawing.Size(301, 25);
            dtp2.TabIndex = 3;
            dtp2.ValueChanged += dtp2_ValueChanged;
            // 
            // dtp1
            // 
            dtp1.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            dtp1.Location = new System.Drawing.Point(400, 14);
            dtp1.Margin = new System.Windows.Forms.Padding(4);
            dtp1.Name = "dtp1";
            dtp1.Size = new System.Drawing.Size(301, 25);
            dtp1.TabIndex = 2;
            dtp1.ValueChanged += dtp1_ValueChanged;
            // 
            // datagridHist
            // 
            datagridHist.AllowUserToAddRows = false;
            datagridHist.AllowUserToDeleteRows = false;
            datagridHist.AllowUserToOrderColumns = true;
            datagridHist.AllowUserToResizeRows = false;
            datagridHist.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            datagridHist.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            datagridHist.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            datagridHist.Location = new System.Drawing.Point(8, 144);
            datagridHist.Margin = new System.Windows.Forms.Padding(13);
            datagridHist.Name = "datagridHist";
            datagridHist.ReadOnly = true;
            datagridHist.Size = new System.Drawing.Size(940, 556);
            datagridHist.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            label1.Location = new System.Drawing.Point(376, 54);
            label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(16, 18);
            label1.TabIndex = 13;
            label1.Text = "a";
            // 
            // txtUser
            // 
            txtUser.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtUser.Location = new System.Drawing.Point(117, 14);
            txtUser.Margin = new System.Windows.Forms.Padding(4);
            txtUser.Name = "txtUser";
            txtUser.Size = new System.Drawing.Size(179, 25);
            txtUser.TabIndex = 1;
            txtUser.TextChanged += txtUser_TextChanged;
            // 
            // lblData
            // 
            lblData.AutoSize = true;
            lblData.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblData.Location = new System.Drawing.Point(353, 16);
            lblData.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblData.Name = "lblData";
            lblData.Size = new System.Drawing.Size(40, 18);
            lblData.TabIndex = 9;
            lblData.Text = "Data";
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblUser.Location = new System.Drawing.Point(46, 17);
            lblUser.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblUser.Name = "lblUser";
            lblUser.Size = new System.Drawing.Size(63, 18);
            lblUser.TabIndex = 7;
            lblUser.Text = "Usuário";
            // 
            // txtItem
            // 
            txtItem.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtItem.Location = new System.Drawing.Point(117, 57);
            txtItem.Margin = new System.Windows.Forms.Padding(4);
            txtItem.Name = "txtItem";
            txtItem.Size = new System.Drawing.Size(179, 25);
            txtItem.TabIndex = 14;
            txtItem.TextChanged += txtItem_TextChanged;
            // 
            // lblItem
            // 
            lblItem.AutoSize = true;
            lblItem.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblItem.Location = new System.Drawing.Point(71, 60);
            lblItem.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblItem.Name = "lblItem";
            lblItem.Size = new System.Drawing.Size(38, 18);
            lblItem.TabIndex = 15;
            lblItem.Text = "Item";
            // 
            // txtObservacao
            // 
            txtObservacao.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtObservacao.Location = new System.Drawing.Point(117, 102);
            txtObservacao.Margin = new System.Windows.Forms.Padding(4);
            txtObservacao.Name = "txtObservacao";
            txtObservacao.Size = new System.Drawing.Size(179, 25);
            txtObservacao.TabIndex = 16;
            txtObservacao.TextChanged += txtObservacao_TextChanged;
            // 
            // lblObservacao
            // 
            lblObservacao.AutoSize = true;
            lblObservacao.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblObservacao.Location = new System.Drawing.Point(15, 105);
            lblObservacao.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblObservacao.Name = "lblObservacao";
            lblObservacao.Size = new System.Drawing.Size(94, 18);
            lblObservacao.TabIndex = 17;
            lblObservacao.Text = "Observação";
            // 
            // frmHistory
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(957, 722);
            Controls.Add(txtObservacao);
            Controls.Add(lblObservacao);
            Controls.Add(txtItem);
            Controls.Add(lblItem);
            Controls.Add(dtp2);
            Controls.Add(dtp1);
            Controls.Add(datagridHist);
            Controls.Add(label1);
            Controls.Add(txtUser);
            Controls.Add(lblData);
            Controls.Add(lblUser);
            Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            Margin = new System.Windows.Forms.Padding(4);
            Name = "frmHistory";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Empréstimos - Histórico";
            Load += frmHistory_Load;
            ((System.ComponentModel.ISupportInitialize)datagridHist).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dtp2;
		private System.Windows.Forms.DateTimePicker dtp1;
		private System.Windows.Forms.DataGridView datagridHist;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox txtUser;
		private System.Windows.Forms.Label lblData;
		private System.Windows.Forms.Label lblUser;
		private System.Windows.Forms.TextBox txtItem;
		private System.Windows.Forms.Label lblItem;
		private System.Windows.Forms.TextBox txtObservacao;
		private System.Windows.Forms.Label lblObservacao;
	}
}