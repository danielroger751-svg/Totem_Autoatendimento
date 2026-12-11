using Forms_TotemAutoatendimento.NovaPasta;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Totem_Autoatendimento.backUrbanPark.Repository;

namespace Forms_TotemAutoatendimento
{
    public partial class frmMenu : Form
    {
        public frmMenu()
        {
            InitializeComponent();
        }
       
        private void hopeMenu_Click(object sender, EventArgs e)
        {
          
        }

        private void frmMenu_Load(object sender, EventArgs e)
        {
        
        }

        private void btnVoltar_Cardapio_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmTela_Inicio formsInicio = new frmTela_Inicio();
            formsInicio.ShowDialog();
            this.Close();
        }

       
        private void flowHanburguer_Paint(object sender, PaintEventArgs e)
        {

        }

      private void CarregarCategorias()
{
    try
    {
        flwCategoria.Controls.Clear();

        MySqlCommand cmd = new MySqlCommand(
            "SELECT ID, Nome FROM Categorias");

        using (var reader = Banco.ExecutarConsulta(cmd))
        {
            while (reader.Read())
            {
               ctCategoriaLanche categoria = new ctCategoriaLanche();

               string nome = reader["Nome"].ToString();

               categoria.NomeCategoria = nome;

               switch (nome)
               {
                case "Hambúrgueres":
                categoria.ImagemCategoria =
                Properties.Resources.iconeHanburguer;
             break;

               case "Combos":
                categoria.ImagemCategoria =
                Properties.Resources.IconeCombo;
               break;

               case "Acompanhamentos":
                 categoria.ImagemCategoria =
                 Properties.Resources.iconeAcompanhamento;
               break;

                case "Bebidas":
                 categoria.ImagemCategoria =
                  Properties.Resources.iconeBebida;
                 break;

                case "Sobremesas":
                 categoria.ImagemCategoria =
                 Properties.Resources.iconeBolo;
                  break;
                        }

                      flwCategoria.Controls.Add(categoria);
            }
        }
    }
    catch (Exception ex)
    {
        MessageBox.Show(ex.Message);
    }
}
    }
}
