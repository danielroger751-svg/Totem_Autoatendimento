namespace Forms_TotemAutoatendimento
{
    partial class frmTela_Inicio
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTela_Inicio));
            hopeTela_Inicio = new ReaLTaiizor.Forms.HopeForm();
            picTela_Inicio = new PictureBox();
            Btn_IniciarPedido = new ReaLTaiizor.Controls.HopeRoundButton();
            ((System.ComponentModel.ISupportInitialize)picTela_Inicio).BeginInit();
            SuspendLayout();
            // 
            // hopeTela_Inicio
            // 
            hopeTela_Inicio.ControlBoxColorH = Color.FromArgb(228, 231, 237);
            hopeTela_Inicio.ControlBoxColorHC = Color.FromArgb(245, 108, 108);
            hopeTela_Inicio.ControlBoxColorN = Color.White;
            hopeTela_Inicio.Dock = DockStyle.Top;
            hopeTela_Inicio.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            hopeTela_Inicio.ForeColor = Color.FromArgb(242, 246, 252);
            hopeTela_Inicio.Image = Properties.Resources.PNG_transparente;
            hopeTela_Inicio.Location = new Point(0, 0);
            hopeTela_Inicio.Name = "hopeTela_Inicio";
            hopeTela_Inicio.Size = new Size(800, 40);
            hopeTela_Inicio.TabIndex = 0;
            hopeTela_Inicio.Text = "Tela Inicial";
            hopeTela_Inicio.ThemeColor = Color.FromArgb(64, 64, 64);
            // 
            // picTela_Inicio
            // 
            picTela_Inicio.Dock = DockStyle.Fill;
            picTela_Inicio.Image = (Image)resources.GetObject("picTela_Inicio.Image");
            picTela_Inicio.Location = new Point(0, 40);
            picTela_Inicio.Name = "picTela_Inicio";
            picTela_Inicio.Size = new Size(800, 410);
            picTela_Inicio.SizeMode = PictureBoxSizeMode.StretchImage;
            picTela_Inicio.TabIndex = 2;
            picTela_Inicio.TabStop = false;
            // 
            // Btn_IniciarPedido
            // 
            Btn_IniciarPedido.BackColor = SystemColors.ActiveCaptionText;
            Btn_IniciarPedido.BorderColor = Color.FromArgb(220, 223, 230);
            Btn_IniciarPedido.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            Btn_IniciarPedido.DangerColor = Color.FromArgb(245, 108, 108);
            Btn_IniciarPedido.DefaultColor = Color.FromArgb(255, 255, 255);
            Btn_IniciarPedido.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Btn_IniciarPedido.HoverTextColor = Color.FromArgb(48, 49, 51);
            Btn_IniciarPedido.InfoColor = Color.FromArgb(144, 147, 153);
            Btn_IniciarPedido.Location = new Point(488, 365);
            Btn_IniciarPedido.Name = "Btn_IniciarPedido";
            Btn_IniciarPedido.PrimaryColor = Color.Gold;
            Btn_IniciarPedido.Size = new Size(190, 40);
            Btn_IniciarPedido.SuccessColor = Color.FromArgb(103, 194, 58);
            Btn_IniciarPedido.TabIndex = 0;
            Btn_IniciarPedido.Text = "Iniciar Pedido";
            Btn_IniciarPedido.TextColor = Color.Black;
            Btn_IniciarPedido.WarningColor = Color.White;
            Btn_IniciarPedido.Click += Btn_IniciarPedido_Click;
            // 
            // frmTela_Inicio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(800, 450);
            Controls.Add(Btn_IniciarPedido);
            Controls.Add(picTela_Inicio);
            Controls.Add(hopeTela_Inicio);
            Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximumSize = new Size(1920, 1040);
            MinimumSize = new Size(190, 40);
            Name = "frmTela_Inicio";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tela de Inicio";
            Load += frmTela_Inicio_Load;
            ((System.ComponentModel.ISupportInitialize)picTela_Inicio).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Forms.HopeForm hopeTela_Inicio;
        private PictureBox picTela_Inicio;
        private ReaLTaiizor.Controls.HopeRoundButton Btn_IniciarPedido;
    }
}