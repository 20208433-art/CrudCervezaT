namespace CrudCerveza
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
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
            // 
            // dgvCervezas
            // 
            dgvCervezas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCervezas.Location = new Point(26, 27);
            dgvCervezas.Name = "dgvCervezas";
            dgvCervezas.Size = new Size(498, 250);
            dgvCervezas.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btneditar);
            groupBox1.Controls.Add(btnElimiar);
            groupBox1.Controls.Add(btnagregar);
            groupBox1.Location = new Point(551, 27);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(230, 250);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Acciones";
            // 
            // btneditar
            // 
            btneditar.Location = new Point(79, 110);
            btneditar.Name = "btneditar";
            btneditar.Size = new Size(75, 23);
            btneditar.TabIndex = 0;
            btneditar.Text = "Editar";
            btneditar.UseVisualStyleBackColor = true;
            btneditar.Click += button3_Click;
            // 
            // btnElimiar
            // 
            btnElimiar.Location = new Point(79, 179);
            btnElimiar.Name = "btnElimiar";
            btnElimiar.Size = new Size(75, 23);
            btnElimiar.TabIndex = 0;
            btnElimiar.Text = "Elimiar";
            btnElimiar.UseVisualStyleBackColor = true;
            btnElimiar.Click += button2_Click;
            // 
            // btnagregar
            // 
            btnagregar.Location = new Point(79, 35);
            btnagregar.Name = "btnagregar";
            btnagregar.Size = new Size(75, 23);
            btnagregar.TabIndex = 0;
            btnagregar.Text = "Agregar";
            btnagregar.UseVisualStyleBackColor = true;
            btnagregar.Click += btnagregar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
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

        #endregion

        private DataGridView dgvCervezas;
        private GroupBox groupBox1;
        private Button btneditar;
        private Button btnElimiar;
        private Button btnagregar;
    }
}
