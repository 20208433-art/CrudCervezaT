using System.Drawing;
using System.Windows.Forms;

namespace CrudCerveza
{
    partial class CervezasForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label labelNombre;
        private Label labelEstilo;
        private Label labelAlcohol;
        private TextBox textNombre;
        private TextBox textEstilo;
        private TextBox textAlcohol;
        private Button Guardar;
        private Button Cancelar;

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
            labelNombre = new Label();
            labelEstilo = new Label();
            labelAlcohol = new Label();
            textNombre = new TextBox();
            textEstilo = new TextBox();
            textAlcohol = new TextBox();
            Guardar = new Button();
            Cancelar = new Button();

            SuspendLayout();

            // labelNombre
            labelNombre.AutoSize = true;
            labelNombre.Location = new Point(40, 25);
            labelNombre.Text = "Nombre";

            // textNombre
            textNombre.Location = new Point(150, 22);
            textNombre.Size = new Size(120, 23);

            // labelEstilo
            labelEstilo.AutoSize = true;
            labelEstilo.Location = new Point(40, 95);
            labelEstilo.Text = "Estilo";

            // textEstilo
            textEstilo.Location = new Point(150, 92);
            textEstilo.Size = new Size(120, 23);

            // labelAlcohol
            labelAlcohol.AutoSize = true;
            labelAlcohol.Location = new Point(40, 165);
            labelAlcohol.Text = "Alcohol (%)";

            // textAlcohol
            textAlcohol.Location = new Point(150, 162);
            textAlcohol.Size = new Size(120, 23);

            // Guardar
            Guardar.Location = new Point(170, 230);
            Guardar.Size = new Size(100, 32);
            Guardar.Text = "Guardar";
            Guardar.Click += Guardar_Click;

            // Cancelar
            Cancelar.Location = new Point(40, 230);
            Cancelar.Size = new Size(100, 32);
            Cancelar.Text = "Cancelar";
            Cancelar.Click += Cancelar_Click;

            // CervezasForm
            ClientSize = new Size(320, 290);
            Controls.Add(labelNombre);
            Controls.Add(textNombre);
            Controls.Add(labelEstilo);
            Controls.Add(textEstilo);
            Controls.Add(labelAlcohol);
            Controls.Add(textAlcohol);
            Controls.Add(Guardar);
            Controls.Add(Cancelar);
            Name = "CervezasForm";
            Text = "Cervezas";
            Load += CervezasForm_Load;

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
