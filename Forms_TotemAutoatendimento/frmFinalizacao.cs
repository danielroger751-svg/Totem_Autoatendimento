using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Forms_TotemAutoatendimento
{
    public partial class frmFinalizacao : Form
    {
        public frmFinalizacao()
        {
            InitializeComponent();
        }

        private void btnVoltar_Para_Inicio_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmTela_Inicio formsInicio = new frmTela_Inicio();
            formsInicio.ShowDialog();

            this.Close();
        }
    }
}
