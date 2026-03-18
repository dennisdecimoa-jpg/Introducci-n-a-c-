namespace EjerciciosIntroduccionAC_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnsaludo_Click(object sender, EventArgs e)
        {
            label1.Text = "Hola a todos";
        }

        private void btndespedida_Click(object sender, EventArgs e)
        {
            label1.Text = "Adios";
            this.Text = "Chao";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            label1.Text = "";
        }
    }
}
