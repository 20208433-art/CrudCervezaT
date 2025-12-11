using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace CrudCerveza
{
    public partial class Form1 : Form
    {
        public List<Cervezas> Cervezas { get; set; }

        public Form1()
        {
            InitializeComponent();
            this.Cervezas = new List<Cervezas>();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.dgvCervezas.DataSource = this.Cervezas;
        }

        private void btnagregar_Click(object sender, EventArgs e)
        {
            CervezasForm cervezasForm = new CervezasForm();

            if (cervezasForm.ShowDialog() == DialogResult.OK)
            {
                this.Cervezas.Add(cervezasForm.Cervezas);

                this.dgvCervezas.DataSource = null;
                this.dgvCervezas.DataSource = this.Cervezas;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (this.dgvCervezas.CurrentRow == null)
            {
                MessageBox.Show("Selecciona una fila.");
                return;
            }

            Cervezas seleccionada = (Cervezas)this.dgvCervezas.CurrentRow.DataBoundItem;
            CervezasForm cervezasForm = new CervezasForm(seleccionada);

            if (cervezasForm.ShowDialog() == DialogResult.OK)
            {
                int index = this.Cervezas.IndexOf(seleccionada);
                this.Cervezas[index] = cervezasForm.Cervezas;

                this.dgvCervezas.DataSource = null;
                this.dgvCervezas.DataSource = this.Cervezas;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (this.dgvCervezas.CurrentRow == null)
            {
                MessageBox.Show("Selecciona una fila.");
                return;
            }

            Cervezas seleccionada = (Cervezas)this.dgvCervezas.CurrentRow.DataBoundItem;
            this.Cervezas.Remove(seleccionada);

            this.dgvCervezas.DataSource = null;
            this.dgvCervezas.DataSource = this.Cervezas;
        }
    }
}
