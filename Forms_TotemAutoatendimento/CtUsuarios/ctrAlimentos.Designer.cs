namespace Forms_TotemAutoatendimento.CtUsuarios
{
    partial class ctrAlimentos
    {
        /// <summary> 
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Designer de Componentes

        /// <summary> 
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            pictureBox1 = new PictureBox();
            labValor_Alimento = new Label();
            labNomeAlimento = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(14, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(117, 84);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // labValor_Alimento
            // 
            labValor_Alimento.AutoSize = true;
            labValor_Alimento.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labValor_Alimento.ForeColor = Color.Gold;
            labValor_Alimento.Location = new Point(51, 136);
            labValor_Alimento.Name = "labValor_Alimento";
            labValor_Alimento.Size = new Size(40, 15);
            labValor_Alimento.TabIndex = 2;
            labValor_Alimento.Text = "label2";
            // 
            // labNomeAlimento
            // 
            labNomeAlimento.AutoSize = true;
            labNomeAlimento.Location = new Point(51, 99);
            labNomeAlimento.Name = "labNomeAlimento";
            labNomeAlimento.Size = new Size(38, 15);
            labNomeAlimento.TabIndex = 3;
            labNomeAlimento.Text = "label2";
            // 
            // ctrAlimentos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            Controls.Add(labNomeAlimento);
            Controls.Add(labValor_Alimento);
            Controls.Add(pictureBox1);
            Name = "ctrAlimentos";
            Size = new Size(147, 160);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private Label labValor_Alimento;
        private Label labNomeAlimento;
    }
}
