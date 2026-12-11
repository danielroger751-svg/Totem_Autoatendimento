namespace Forms_TotemAutoatendimento.NovaPasta
{
    partial class ctCategoriaLanche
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
            picImagemCategoria = new PictureBox();
            labNomeCategoria = new Label();
            ((System.ComponentModel.ISupportInitialize)picImagemCategoria).BeginInit();
            SuspendLayout();
            // 
            // picImagemCategoria
            // 
            picImagemCategoria.Location = new Point(12, 8);
            picImagemCategoria.Name = "picImagemCategoria";
            picImagemCategoria.Size = new Size(62, 50);
            picImagemCategoria.TabIndex = 0;
            picImagemCategoria.TabStop = false;
            // 
            // labNomeCategoria
            // 
            labNomeCategoria.AutoSize = true;
            labNomeCategoria.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labNomeCategoria.ForeColor = Color.White;
            labNomeCategoria.Location = new Point(110, 30);
            labNomeCategoria.Name = "labNomeCategoria";
            labNomeCategoria.Size = new Size(45, 17);
            labNomeCategoria.TabIndex = 1;
            labNomeCategoria.Text = "label1";
            // 
            // ctCategoriaLanche
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.WindowFrame;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(labNomeCategoria);
            Controls.Add(picImagemCategoria);
            Name = "ctCategoriaLanche";
            Size = new Size(178, 63);
            ((System.ComponentModel.ISupportInitialize)picImagemCategoria).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion


        private PictureBox picImagemCategoria;
        private Label labNomeCategoria;
    }
}
