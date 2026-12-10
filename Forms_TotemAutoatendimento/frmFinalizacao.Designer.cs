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
            hopeRoundButton1 = new ReaLTaiizor.Controls.HopeRoundButton();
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
            // hopeRoundButton1
            // 
            hopeRoundButton1.BackColor = Color.Transparent;
            hopeRoundButton1.BackgroundImage = Properties.Resources.Pedido_Finalizado;
            hopeRoundButton1.BorderColor = Color.FromArgb(220, 223, 230);
            hopeRoundButton1.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            hopeRoundButton1.DangerColor = Color.FromArgb(245, 108, 108);
            hopeRoundButton1.DefaultColor = Color.FromArgb(255, 255, 255);
            hopeRoundButton1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            hopeRoundButton1.HoverTextColor = Color.FromArgb(48, 49, 51);
            hopeRoundButton1.InfoColor = Color.FromArgb(144, 147, 153);
            hopeRoundButton1.Location = new Point(320, 338);
            hopeRoundButton1.Name = "hopeRoundButton1";
            hopeRoundButton1.PrimaryColor = Color.Gold;
            hopeRoundButton1.Size = new Size(190, 40);
            hopeRoundButton1.SuccessColor = Color.FromArgb(103, 194, 58);
            hopeRoundButton1.TabIndex = 0;
            hopeRoundButton1.Text = "Voltar ao Inicio";
            hopeRoundButton1.TextColor = Color.Black;
            hopeRoundButton1.WarningColor = Color.FromArgb(230, 162, 60);
            // 
            // frmFinalizacao
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(800, 450);
            Controls.Add(hopeRoundButton1);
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
        private ReaLTaiizor.Controls.HopeRoundButton hopeRoundButton1;
    }
}