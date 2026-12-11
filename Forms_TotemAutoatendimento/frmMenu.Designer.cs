namespace Forms_TotemAutoatendimento
{
    partial class frmMenu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMenu));
            hopeMenu = new ReaLTaiizor.Forms.HopeForm();
            hopeRoundButton1 = new ReaLTaiizor.Controls.HopeRoundButton();
            flowHanburguer = new FlowLayoutPanel();
            flwCategoria = new FlowLayoutPanel();
            btnVoltar_Cardapio = new ReaLTaiizor.Controls.HopeRoundButton();
            picMenu = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)picMenu).BeginInit();
            SuspendLayout();
            // 
            // hopeMenu
            // 
            hopeMenu.ControlBoxColorH = Color.FromArgb(228, 231, 237);
            hopeMenu.ControlBoxColorHC = Color.FromArgb(245, 108, 108);
            hopeMenu.ControlBoxColorN = Color.White;
            hopeMenu.Dock = DockStyle.Top;
            hopeMenu.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            hopeMenu.ForeColor = Color.FromArgb(242, 246, 252);
            hopeMenu.Image = Properties.Resources.PNG_transparente;
            hopeMenu.Location = new Point(0, 0);
            hopeMenu.Name = "hopeMenu";
            hopeMenu.Size = new Size(800, 40);
            hopeMenu.TabIndex = 0;
            hopeMenu.Text = "Menu";
            hopeMenu.ThemeColor = Color.FromArgb(64, 64, 64);
            hopeMenu.Click += hopeMenu_Click;
            // 
            // hopeRoundButton1
            // 
            hopeRoundButton1.BorderColor = Color.FromArgb(220, 223, 230);
            hopeRoundButton1.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            hopeRoundButton1.DangerColor = Color.FromArgb(245, 108, 108);
            hopeRoundButton1.DefaultColor = Color.FromArgb(255, 255, 255);
            hopeRoundButton1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            hopeRoundButton1.ForeColor = Color.Crimson;
            hopeRoundButton1.HoverTextColor = Color.FromArgb(48, 49, 51);
            hopeRoundButton1.InfoColor = Color.FromArgb(144, 147, 153);
            hopeRoundButton1.Location = new Point(543, 400);
            hopeRoundButton1.Name = "hopeRoundButton1";
            hopeRoundButton1.PrimaryColor = Color.Gold;
            hopeRoundButton1.Size = new Size(216, 40);
            hopeRoundButton1.SuccessColor = Color.FromArgb(103, 194, 58);
            hopeRoundButton1.TabIndex = 0;
            hopeRoundButton1.Text = "Adicionar ao Carrinho";
            hopeRoundButton1.TextColor = Color.Black;
            hopeRoundButton1.WarningColor = Color.FromArgb(230, 162, 60);
            // 
            // flowHanburguer
            // 
            flowHanburguer.AutoScroll = true;
            flowHanburguer.BackColor = Color.Transparent;
            flowHanburguer.Location = new Point(150, 125);
            flowHanburguer.Name = "flowHanburguer";
            flowHanburguer.Size = new Size(609, 268);
            flowHanburguer.TabIndex = 2;
            flowHanburguer.Paint += flowHanburguer_Paint;
            // 
            // flwCategoria
            // 
            flwCategoria.Location = new Point(12, 125);
            flwCategoria.Name = "flwCategoria";
            flwCategoria.Size = new Size(120, 233);
            flwCategoria.TabIndex = 3;
            // 
            // btnVoltar_Cardapio
            // 
            btnVoltar_Cardapio.BorderColor = Color.FromArgb(220, 223, 230);
            btnVoltar_Cardapio.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnVoltar_Cardapio.DangerColor = Color.FromArgb(245, 108, 108);
            btnVoltar_Cardapio.DefaultColor = Color.FromArgb(255, 255, 255);
            btnVoltar_Cardapio.Font = new Font("Segoe UI", 12F);
            btnVoltar_Cardapio.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnVoltar_Cardapio.InfoColor = Color.FromArgb(144, 147, 153);
            btnVoltar_Cardapio.Location = new Point(12, 400);
            btnVoltar_Cardapio.Name = "btnVoltar_Cardapio";
            btnVoltar_Cardapio.PrimaryColor = Color.FromArgb(64, 64, 64);
            btnVoltar_Cardapio.Size = new Size(120, 40);
            btnVoltar_Cardapio.SuccessColor = Color.FromArgb(103, 194, 58);
            btnVoltar_Cardapio.TabIndex = 4;
            btnVoltar_Cardapio.Text = "Voltar";
            btnVoltar_Cardapio.TextColor = Color.White;
            btnVoltar_Cardapio.WarningColor = Color.FromArgb(230, 162, 60);
            btnVoltar_Cardapio.Click += btnVoltar_Cardapio_Click;
            // 
            // picMenu
            // 
            picMenu.Dock = DockStyle.Fill;
            picMenu.Image = Properties.Resources._02_novo_cardapio_fundo_1_;
            picMenu.Location = new Point(0, 40);
            picMenu.Name = "picMenu";
            picMenu.Size = new Size(800, 410);
            picMenu.SizeMode = PictureBoxSizeMode.StretchImage;
            picMenu.TabIndex = 5;
            picMenu.TabStop = false;
            // 
            // frmMenu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(800, 450);
            Controls.Add(btnVoltar_Cardapio);
            Controls.Add(flwCategoria);
            Controls.Add(flowHanburguer);
            Controls.Add(hopeRoundButton1);
            Controls.Add(picMenu);
            Controls.Add(hopeMenu);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximumSize = new Size(1920, 1040);
            MinimumSize = new Size(190, 40);
            Name = "frmMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmMenu";
            Load += frmMenu_Load;
            ((System.ComponentModel.ISupportInitialize)picMenu).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Forms.HopeForm hopeMenu;
        private ReaLTaiizor.Controls.HopeRoundButton hopeRoundButton1;
        private FlowLayoutPanel flowHanburguer;
        private FlowLayoutPanel flowLayoutPanel2;
        private FlowLayoutPanel flwCategoria;
        private ReaLTaiizor.Controls.HopeRoundButton btnVoltar_Cardapio;
        private PictureBox picMenu;
        private PictureBox pictureBox2;
    }
}