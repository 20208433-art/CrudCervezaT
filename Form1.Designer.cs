using System.Drawing;
using System.Windows.Forms;

namespace CrudCerveza
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private DataGridView dgvCervezas;
        private GroupBox groupBox1;
        private Button btneditar;
        private Button btnElimiar;
        private Button btnagregar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvCervezas = new DataGridView();
            groupBox1 = new GroupBox();
            btneditar = new Button();
            btnElimiar = new Button();
            btnagregar = new Button();

            ((System.ComponentModel.ISupportInitialize)dgvCervezas).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();

            // dgvCervezas
            dgvCervezas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCervezas.Location = new Point(26, 27);
            dgvCervezas.Name = "dgvCervezas";
            dgvCervezas.Size = new Size(498, 250);

            // groupBox1
            groupBox1.Controls.Add(btneditar);
            groupBox1.Controls.Add(btnElimiar);
            groupBox1.Controls.Add(btnagregar);
            groupBox1.Location = new Point(551, 27);
            groupBox1.Size = new Size(230, 250);
            groupBox1.Text = "Acciones";

            // btnagregar
            btnagregar.Location = new Point(79, 35);
            btnagregar.Text = "Agregar";
            btnagregar.Click += btnagregar_Click;

            // btneditar
            btneditar.Location = new Point(79, 110);
            btneditar.Text = "Editar";
            btneditar.Click += button3_Click;

            // btnElimiar
            btnElimiar.Location = new Point(79, 179);
            btnElimiar.Text = "Eliminar";
            btnElimiar.Click += button2_Click;

            // Form1
            ClientSize = new Size(812, 290);
            Controls.Add(groupBox1);
            Controls.Add(dgvCervezas);
            Name = "Form1";
            Text = "CRUD Cervezas";
            Load += Form1_Load;

            ((System.ComponentModel.ISupportInitialize)dgvCervezas).EndInit();
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
