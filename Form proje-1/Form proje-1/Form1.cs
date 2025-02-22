namespace Form_proje_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_MouseHover(object sender, EventArgs e)
        {
            Buton.BackColor = Color.Red;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label1.Text = "Çalýþkanlýk";
            Buton.Text = "Disiplin";
            Buton.BackColor = Color.Yellow;
            Buton.ForeColor = Color.Black;
            label2.Text = "Hýrs";
            label2.BackColor = Color.White;
            label2.ForeColor = Color.Red;
            butonn.Size = new Size(90, 120);

        }

        private void label1_Click(object sender, EventArgs e)
        {
            Buton.Text = "Baþarý";
            Buton.ForeColor = Color.Red;
            Buton.BackColor = Color.Transparent;
            butonn.ForeColor = Color.Black;
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Buton.Text = "Mücadele";
            Buton.BackColor = Color.Transparent;
            Buton.ForeColor = Color.Green;
            butonn.Text = "Düþünmek";
            butonn.ForeColor = Color.Blue;
        }

        private void buton2_Click(object sender, EventArgs e)
        {
            Buton.Size = new Size(80, 100);
            butonn.BackColor = Color.Transparent;
            Buton.Text = "Üretkenlik";
            Buton.ForeColor= Color.Blue;
        }
    }
}
