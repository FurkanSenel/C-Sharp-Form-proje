namespace Form_proje_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            for (int j = 0; j < 5; j++)
            {
                for (int i = 0; i < 5; i++)
                {
                    Label item = new Label();
                    item.Size = new Size(50, 50);
                    item.Location = new Point(50 + i * 60, 50 + j * 60);
                    //50 olduðundan 50'den büyük deðerle çarpýldý.
                    item.BackColor = Color.Black;
                    Controls.Add(item);
                }
            }
        }
    }
}
