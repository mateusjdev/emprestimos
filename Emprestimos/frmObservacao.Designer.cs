namespace Emprestimos
{
	partial class frmObservacao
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmObservacao));
            lblObs = new System.Windows.Forms.Label();
            txtObservacao = new System.Windows.Forms.TextBox();
            btnEmprestar = new System.Windows.Forms.Button();
            btnCancelar = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // lblObs
            // 
            lblObs.AutoSize = true;
            lblObs.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblObs.Location = new System.Drawing.Point(14, 29);
            lblObs.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblObs.Name = "lblObs";
            lblObs.Size = new System.Drawing.Size(289, 20);
            lblObs.TabIndex = 0;
            lblObs.Text = "Pra quem está sendo emprestado?";
            // 
            // txtObservacao
            // 
            txtObservacao.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtObservacao.Location = new System.Drawing.Point(19, 68);
            txtObservacao.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            txtObservacao.Name = "txtObservacao";
            txtObservacao.Size = new System.Drawing.Size(446, 26);
            txtObservacao.TabIndex = 1;
            // 
            // btnEmprestar
            // 
            btnEmprestar.BackColor = System.Drawing.Color.FromArgb(128, 255, 128);
            btnEmprestar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnEmprestar.Location = new System.Drawing.Point(332, 128);
            btnEmprestar.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnEmprestar.Name = "btnEmprestar";
            btnEmprestar.Size = new System.Drawing.Size(133, 39);
            btnEmprestar.TabIndex = 2;
            btnEmprestar.Text = "Emprestar";
            btnEmprestar.UseVisualStyleBackColor = false;
            btnEmprestar.Click += btnEmprestar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = System.Drawing.Color.FromArgb(255, 128, 128);
            btnCancelar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnCancelar.Location = new System.Drawing.Point(19, 128);
            btnCancelar.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new System.Drawing.Size(133, 39);
            btnCancelar.TabIndex = 3;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // frmObservacao
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(479, 181);
            Controls.Add(btnCancelar);
            Controls.Add(btnEmprestar);
            Controls.Add(txtObservacao);
            Controls.Add(lblObs);
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            Name = "frmObservacao";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Observação";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblObs;
		private System.Windows.Forms.TextBox txtObservacao;
		private System.Windows.Forms.Button btnEmprestar;
		private System.Windows.Forms.Button btnCancelar;
	}
}