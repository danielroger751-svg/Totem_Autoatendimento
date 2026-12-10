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
            picIMG_Categoria = new PictureBox();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)picIMG_Categoria).BeginInit();
            SuspendLayout();
            // 
            // picIMG_Categoria
            // 
            picIMG_Categoria.Location = new Point(6, 8);
            picIMG_Categoria.Name = "picIMG_Categoria";
            picIMG_Categoria.Size = new Size(60, 46);
            picIMG_Categoria.TabIndex = 0;
            picIMG_Categoria.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(91, 22);
            label1.Name = "label1";
            label1.Size = new Size(51, 21);
            label1.TabIndex = 1;
            label1.Text = "label1";
            // 
            // ctCategoriaLanche
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.WindowFrame;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(label1);
            Controls.Add(picIMG_Categoria);
            Name = "ctCategoriaLanche";
            Size = new Size(178, 63);
            ((System.ComponentModel.ISupportInitialize)picIMG_Categoria).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picIMG_Categoria;
        private Label label1;
    }
}
