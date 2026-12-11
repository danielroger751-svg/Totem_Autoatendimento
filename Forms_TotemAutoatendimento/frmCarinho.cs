using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Forms_TotemAutoatendimento
{
    public partial class frmCarinho : Form
    {
        public frmCarinho()
        {
            InitializeComponent();
        }

        private void frmCarinho_Load(object sender, EventArgs e)
        {

        }

        private void BtnVotar_Carrinho_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmMenu formsMenu = new frmMenu();
            formsMenu.ShowDialog();
            this.Close();
        }

       
    }
}
