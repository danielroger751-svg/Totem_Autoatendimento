using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Forms_TotemAutoatendimento
{
    public partial class frmTela_Inicio : Form
    {
        public frmTela_Inicio()
        {
            InitializeComponent();
        }

        private void frmTela_Inicio_Load(object sender, EventArgs e)
        {

        }

        private void Btn_IniciarPedido_Click(object sender, EventArgs e)
        {
            this.Hide();
            var Menu = new frmMenu();
            Menu.ShowDialog();

            this.Close();
        }
    }
}
