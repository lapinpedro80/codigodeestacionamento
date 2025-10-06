namespace Estacionamento
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void cadastrarCarroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmCarros carros = new FrmCarros();
            carros.MdiParent = this;
            carros.Show();
        }

        private void cadastrarVagaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmVagas vagas = new FrmVagas();
            vagas.MdiParent = this;
            vagas.Show();
        }
    }
}
