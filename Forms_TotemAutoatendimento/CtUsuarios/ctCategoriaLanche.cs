using System;
using System.Drawing;
using System.Windows.Forms;

namespace Forms_TotemAutoatendimento.NovaPasta
{
    public partial class ctCategoriaLanche : UserControl
    {
        public ctCategoriaLanche()
        {
            InitializeComponent();
        }

        public string NomeCategoria
        {
            get { return labNomeCategoria.Text; }
            set { labNomeCategoria.Text = value; }
        }

        public Image ImagemCategoria
        {
            get { return picImagemCategoria.Image; }
            set { picImagemCategoria.Image = value; }
        }
    }
}