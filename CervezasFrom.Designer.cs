namespace CrudCerveza
{
    partial class CervezasFrom
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtNombre = new Label();
            txtAlcohol = new Label();
            txtEstilo = new Label();
            Guardar = new Button();
            Cancelar = new Button();
            textNombre = new TextBox();
            textEstilo = new TextBox();
            Alcohol = new TextBox();
            SuspendLayout();
            // 
            // txtNombre
            // 
            txtNombre.AutoSize = true;
            txtNombre.Location = new Point(52, 29);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(51, 15);
            txtNombre.TabIndex = 0;
            txtNombre.Text = "Nombre";
            txtNombre.Click += label1_Click;
            // 
            // txtAlcohol
            // 
            txtAlcohol.AutoSize = true;
            txtAlcohol.Location = new Point(52, 168);
            txtAlcohol.Name = "txtAlcohol";
            txtAlcohol.Size = new Size(48, 15);
            txtAlcohol.TabIndex = 0;
            txtAlcohol.Text = "Alcohol";
            txtAlcohol.Click += label1_Click;
            // 
            // txtEstilo
            // 
            txtEstilo.AutoSize = true;
            txtEstilo.Location = new Point(52, 99);
            txtEstilo.Name = "txtEstilo";
            txtEstilo.Size = new Size(35, 15);
            txtEstilo.TabIndex = 0;
            txtEstilo.Text = "Estilo";
            txtEstilo.Click += label1_Click;
            // 
            // Guardar
            // 
            Guardar.Location = new Point(186, 244);
            Guardar.Name = "Guardar";
            Guardar.Size = new Size(115, 33);
            Guardar.TabIndex = 2;
            Guardar.Text = "Guardar";
            Guardar.UseVisualStyleBackColor = true;
            Guardar.Click += Guardar_Click;
            // 
            // Cancelar
            // 
            Cancelar.Location = new Point(33, 244);
            Cancelar.Name = "Cancelar";
            Cancelar.Size = new Size(118, 28);
            Cancelar.TabIndex = 3;
            Cancelar.Text = "Cancelar";
            Cancelar.UseVisualStyleBackColor = true;
            Cancelar.Click += Cancelar_Click;
            // 
            // textNombre
            // 
            textNombre.Location = new Point(155, 26);
            textNombre.Name = "textNombre";
            textNombre.Size = new Size(100, 23);
            textNombre.TabIndex = 4;
            // 
            // textEstilo
            // 
            textEstilo.Location = new Point(155, 96);
            textEstilo.Name = "textEstilo";
            textEstilo.Size = new Size(100, 23);
            textEstilo.TabIndex = 4;
            // 
            // Alcohol
            // 
            Alcohol.Location = new Point(155, 165);
            Alcohol.Name = "Alcohol";
            Alcohol.Size = new Size(100, 23);
            Alcohol.TabIndex = 4;
            // 
            // CervezasFrom
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(313, 289);
            Controls.Add(Alcohol);
            Controls.Add(textEstilo);
            Controls.Add(textNombre);
            Controls.Add(Cancelar);
            Controls.Add(Guardar);
            Controls.Add(txtAlcohol);
            Controls.Add(txtEstilo);
            Controls.Add(txtNombre);
            Name = "CervezasFrom";
            Text = "CervezasFrom";
            Load += CervezasFrom_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label txtNombre;
        private Label txtAlcohol;
        private Label txtEstilo;
        private Button Guardar;
        private Button Cancelar;
        private TextBox textNombre;
        private TextBox textEstilo;
        private TextBox Alcohol;
    }
}