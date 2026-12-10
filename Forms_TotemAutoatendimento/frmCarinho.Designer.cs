namespace Forms_TotemAutoatendimento
{
    partial class frmCarinho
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
            hopeCarrinho = new ReaLTaiizor.Forms.HopeForm();
            pictureBox1 = new PictureBox();
            flowLayoutPanel1 = new FlowLayoutPanel();
            flowLayoutPanel2 = new FlowLayoutPanel();
            BtnVotar_Carrinho = new ReaLTaiizor.Controls.HopeRoundButton();
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // hopeCarrinho
            // 
            hopeCarrinho.ControlBoxColorH = Color.FromArgb(228, 231, 237);
            hopeCarrinho.ControlBoxColorHC = Color.FromArgb(245, 108, 108);
            hopeCarrinho.ControlBoxColorN = Color.White;
            hopeCarrinho.Dock = DockStyle.Top;
            hopeCarrinho.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            hopeCarrinho.ForeColor = Color.FromArgb(242, 246, 252);
            hopeCarrinho.Image = Properties.Resources.PNG_transparente;
            hopeCarrinho.Location = new Point(0, 0);
            hopeCarrinho.Name = "hopeCarrinho";
            hopeCarrinho.Size = new Size(800, 40);
            hopeCarrinho.TabIndex = 0;
            hopeCarrinho.Text = "Carrinho";
            hopeCarrinho.ThemeColor = Color.FromArgb(64, 64, 64);
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Image = Properties.Resources._03_fundo_vazio;
            pictureBox1.Location = new Point(3, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(761, 0);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(pictureBox1);
            flowLayoutPanel1.Location = new Point(25, 96);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(523, 206);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.Location = new Point(566, 96);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(222, 342);
            flowLayoutPanel2.TabIndex = 0;
            // 
            // BtnVotar_Carrinho
            // 
            BtnVotar_Carrinho.BorderColor = Color.FromArgb(220, 223, 230);
            BtnVotar_Carrinho.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            BtnVotar_Carrinho.DangerColor = Color.FromArgb(245, 108, 108);
            BtnVotar_Carrinho.DefaultColor = Color.FromArgb(255, 255, 255);
            BtnVotar_Carrinho.Font = new Font("Segoe UI", 12F);
            BtnVotar_Carrinho.HoverTextColor = Color.FromArgb(48, 49, 51);
            BtnVotar_Carrinho.InfoColor = Color.FromArgb(144, 147, 153);
            BtnVotar_Carrinho.Location = new Point(25, 398);
            BtnVotar_Carrinho.Name = "BtnVotar_Carrinho";
            BtnVotar_Carrinho.PrimaryColor = Color.FromArgb(64, 64, 64);
            BtnVotar_Carrinho.Size = new Size(122, 40);
            BtnVotar_Carrinho.SuccessColor = Color.FromArgb(103, 194, 58);
            BtnVotar_Carrinho.TabIndex = 0;
            BtnVotar_Carrinho.Text = "Voltar";
            BtnVotar_Carrinho.TextColor = Color.White;
            BtnVotar_Carrinho.WarningColor = Color.FromArgb(230, 162, 60);
            // 
            // pictureBox2
            // 
            pictureBox2.Dock = DockStyle.Fill;
            pictureBox2.Image = Properties.Resources._03_carrinho_fundo;
            pictureBox2.Location = new Point(0, 40);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(800, 410);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // frmCarinho
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(800, 450);
            Controls.Add(BtnVotar_Carrinho);
            Controls.Add(flowLayoutPanel2);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(pictureBox2);
            Controls.Add(hopeCarrinho);
            FormBorderStyle = FormBorderStyle.None;
            MaximumSize = new Size(1920, 1040);
            MinimumSize = new Size(190, 40);
            Name = "frmCarinho";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Carinho";
            Load += frmCarinho_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            flowLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Forms.HopeForm hopeCarrinho;
        private PictureBox pictureBox1;
        private FlowLayoutPanel flowLayoutPanel1;
        private FlowLayoutPanel flowLayoutPanel2;
        private ReaLTaiizor.Controls.HopeRoundButton BtnVotar_Carrinho;
        private PictureBox pictureBox2;
    }
}