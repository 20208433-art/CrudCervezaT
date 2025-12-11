using System;
using System.Windows.Forms;

namespace CrudCerveza
{
    public partial class CervezasForm : Form
    {
        public Cervezas Cervezas { get; set; }

        public CervezasForm()
        {
            InitializeComponent();
            this.Cervezas = new Cervezas();
        }

        public CervezasForm(Cervezas cervezas)
        {
            InitializeComponent();
            this.Cervezas = cervezas;
        }

        private void CervezasForm_Load(object sender, EventArgs e)
        {
            this.textNombre.Text = this.Cervezas.Nombre;
            this.textEstilo.Text = this.Cervezas.Estilo;
            this.textAlcohol.Text = this.Cervezas.Alcohol.ToString();
        }

        private void Guardar_Click(object sender, EventArgs e)
        {
            this.Cervezas.Nombre = this.textNombre.Text;
            this.Cervezas.Estilo = this.textEstilo.Text;
            this.Cervezas.Alcohol = double.Parse(this.textAlcohol.Text);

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
