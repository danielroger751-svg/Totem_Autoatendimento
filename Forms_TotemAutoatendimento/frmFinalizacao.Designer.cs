namespace Forms_TotemAutoatendimento
{
    partial class frmFinalizacao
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmFinalizacao));
            hopeFinalizacao = new ReaLTaiizor.Forms.HopeForm();
            picPedido_Finalizado = new PictureBox();
            btnVoltar_Para_Inicio = new ReaLTaiizor.Controls.HopeRoundButton();
            ((System.ComponentModel.ISupportInitialize)picPedido_Finalizado).BeginInit();
            SuspendLayout();
            // 
            // hopeFinalizacao
            // 
            hopeFinalizacao.ControlBoxColorH = Color.FromArgb(228, 231, 237);
            hopeFinalizacao.ControlBoxColorHC = Color.FromArgb(245, 108, 108);
            hopeFinalizacao.ControlBoxColorN = Color.White;
            hopeFinalizacao.Dock = DockStyle.Top;
            hopeFinalizacao.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            hopeFinalizacao.ForeColor = Color.FromArgb(242, 246, 252);
            hopeFinalizacao.Image = Properties.Resources.PNG_transparente;
            hopeFinalizacao.Location = new Point(0, 0);
            hopeFinalizacao.Name = "hopeFinalizacao";
            hopeFinalizacao.Size = new Size(800, 40);
            hopeFinalizacao.TabIndex = 0;
            hopeFinalizacao.Text = "Finalização";
            hopeFinalizacao.ThemeColor = Color.FromArgb(64, 64, 64);
            // 
            // picPedido_Finalizado
            // 
            picPedido_Finalizado.Dock = DockStyle.Fill;
            picPedido_Finalizado.Image = Properties.Resources._04_pedido_realizado;
            picPedido_Finalizado.Location = new Point(0, 40);
            picPedido_Finalizado.Name = "picPedido_Finalizado";
            picPedido_Finalizado.Size = new Size(800, 410);
            picPedido_Finalizado.SizeMode = PictureBoxSizeMode.StretchImage;
            picPedido_Finalizado.TabIndex = 1;
            picPedido_Finalizado.TabStop = false;
            // 
            // btnVoltar_Para_Inicio
            // 
            btnVoltar_Para_Inicio.BackColor = Color.Transparent;
            btnVoltar_Para_Inicio.BorderColor = Color.FromArgb(220, 223, 230);
            btnVoltar_Para_Inicio.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnVoltar_Para_Inicio.DangerColor = Color.FromArgb(245, 108, 108);
            btnVoltar_Para_Inicio.DefaultColor = Color.FromArgb(255, 255, 255);
            btnVoltar_Para_Inicio.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVoltar_Para_Inicio.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnVoltar_Para_Inicio.InfoColor = Color.FromArgb(144, 147, 153);
            btnVoltar_Para_Inicio.Location = new Point(320, 338);
            btnVoltar_Para_Inicio.Name = "btnVoltar_Para_Inicio";
            btnVoltar_Para_Inicio.PrimaryColor = Color.Gold;
            btnVoltar_Para_Inicio.Size = new Size(190, 40);
            btnVoltar_Para_Inicio.SuccessColor = Color.FromArgb(103, 194, 58);
            btnVoltar_Para_Inicio.TabIndex = 0;
            btnVoltar_Para_Inicio.Text = "Voltar ao Inicio";
            btnVoltar_Para_Inicio.TextColor = Color.Black;
            btnVoltar_Para_Inicio.WarningColor = Color.FromArgb(230, 162, 60);
            btnVoltar_Para_Inicio.Click += btnVoltar_Para_Inicio_Click;
            // 
            // frmFinalizacao
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(800, 450);
            Controls.Add(btnVoltar_Para_Inicio);
            Controls.Add(picPedido_Finalizado);
            Controls.Add(hopeFinalizacao);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximumSize = new Size(1920, 1040);
            MinimumSize = new Size(190, 40);
            Name = "frmFinalizacao";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Finalização";
            ((System.ComponentModel.ISupportInitialize)picPedido_Finalizado).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Forms.HopeForm hopeFinalizacao;
        private PictureBox picPedido_Finalizado;
        private ReaLTaiizor.Controls.HopeRoundButton btnVoltar_Para_Inicio;
    }
}