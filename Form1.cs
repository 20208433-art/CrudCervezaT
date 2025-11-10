namespace CrudCerveza
{
    public partial class Form1 : Form
    {
        public List<Cervezas> Cervezas {  get; set; }
        public Form1()
        {
            InitializeComponent();
            this.Cervezas = new List<Cervezas>();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Cervezas? seleccionada = (Cervezas)this.dgvCervezas.CurrentRow.DataBoundItem;
            CervezasForm cervezasForm = new CervezasForm(seleccionada);
            if (CervezasForm.ShowDialog() == DialogResult.OK)
            {
                Cervezas? editar = this.Cervezas.FirstOrDefault(c=>c==seleccionada);
                editar = cervezasForm.Cervezas;
                this.dgvCervezas.DataSource = this.Cervezas.ToList();
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Cervezas? seleccionada = (Cervezas)this.dgvCervezas.CurrentRow.DataBoundItem;
            this.Cervezas.Remove(seleccionada);
            this.dgvCervezas.DataSource = this.Cervezas.ToList();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.dgvCervezas.DataSource = Cervezas;


        }

        private void btnagregar_Click(object sender, EventArgs e)
        {
            CervezasForm cervezasForm = new CervezasForm();
            if (CervezasForm.ShowDialog() == DialogResult.OK)
            {
                this.Cervezas.Add(cervezasForm.Cervezas);
                this.dgvCervezas.DataSource = this.Cervezas.ToList();
            }

        }
    }
}
