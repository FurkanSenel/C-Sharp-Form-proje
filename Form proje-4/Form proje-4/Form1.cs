namespace Form_proje_4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                double a, b, c, delta, x1, x2, z;
                a = Convert.ToDouble(textBox1.Text);
                b = Convert.ToDouble(textBox2.Text);
                c = Convert.ToDouble(textBox3.Text);
                delta = b * b - 4 * a * c;
                delta = Math.Abs(delta);
                z = Math.Sqrt(delta) / (2 * a);
                if (delta < 0)
                {
                    delta = Math.Abs(delta);
                    z = Math.Sqrt(delta) / (2 * a);
                    if (b == 0)
                    {
                        textBox4.Text = "+" + z.ToString() + "i";
                        textBox5.Text = "-" + z.ToString() + "i";
                    }
                    else
                    {
                        textBox4.Text = Convert.ToString((-b / (2 * a))) + "+" + z.ToString() + "i";
                        textBox5.Text = Convert.ToString((-b / (2 * a))) + "-" + z.ToString() + "i";
                    }
                }
                else
                {
                    x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                    x2 = (-b - Math.Sqrt(delta)) / (2 * a);
                    textBox4.Text = x1.ToString();
                    textBox5.Text = x2.ToString();

                }
            }
            catch
            {

                MessageBox.Show("Hata Oluþtu.");
            }
            
        }
        
        private void Form1_Load(object sender, EventArgs e)
        {
            
            textBox1.Text = "1";
            textBox2.Text = "0";
            textBox3.Text = "-4";
            textBox4.Text = "Birinci Kök";
            textBox5.Text = "Ýkinci Kök";
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = "1";
            textBox2.Text = "0";
            textBox3.Text = "-4";
            textBox4.Text = "Birinci kök";
            textBox5.Text = "Ýkinci kök";
            
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }
    }

}
