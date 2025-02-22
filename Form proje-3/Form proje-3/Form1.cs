namespace Form_proje_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            for (int j = 0; j <= 10; j++)
            {
                for (int i = 0; i <= 10; i++)
                {
                    Button butn = new Button();
                    butn.Font = new Font("Software", 14);
                    butn.BackColor = Color.Blue;
                    butn.Size = new Size(50, 40);
                    butn.Location = new Point(25 + i * 70, 20 + j * 50);
                    Controls.Add(butn);
                    //this.Controls.Add( butn );
                    butn.Text = (i + 1).ToString();
                    butn.ForeColor = Color.White;
                    if (j == 0)
                    {
                        butn.Text = (i + 1).ToString();
                    }
                    else
                    {
                        butn.Text = j.ToString() + (i+1).ToString();
                    }
                    if (i == 9)
                    {
                        butn.Text = (j + 1).ToString() + "0";
                    }
                    if (butn.Text == "50")
                    {
                        butn.BackColor = Color.Red;
                    }
                    
                }
            }
            
            
        }
    }
}
