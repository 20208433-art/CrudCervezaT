using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CrudCerveza
{
    public partial class CervezasFrom : Form
    {
        public Cervezas Cervezas { get; set; }
        public CervezasFrom()
        {
            InitializeComponent();
            this.Cervezas = new Cervezas();
        }

        public CervezasForm(Cervezas Cervezas)
        {
            this.Cervezas = Cervezas;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void CervezasFrom_Load(object sender, EventArgs e)
        {
            this.txtNombre.Text = this.Cervezas.Nombre;
            this.txtEstilo.Text = this.Cervezas.Estilo;
            this.txtAlcohol.Text = this.Cervezas.Alcohol.ToString();
        }

        private void Guardar_Click(object sender, EventArgs e)
        {
            this.Cervezas.Nombre = this.txtNombre.Text;
            this.Cervezas.Estilo = this.txtEstilo.Text;
            this.Cervezas.Alcohol = double.Parse(this.txtAlcohol.Text);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void Cancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
