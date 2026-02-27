namespace Practika
{
    public partial class FormAdmin : Form
    {
        public FormAdmin()
        {
            InitializeComponent();
        }

        private void FormAdmin_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Form Form1 = new Form1();
            Form1.Show();
            this.Hide();
        }

        private void FormAdmin_Load(object sender, EventArgs e)
        {
            string filePath = "C:\\Users\\ivang\\Downloads\\Кутовой\\Practika\\bin\\Debug\\net8.0-windows\\Text.txt";
            listBoxZakaz.Items.Clear();
            String[] lines = File.ReadAllLines(filePath);
            foreach (String line in lines)
            {
                listBoxZakaz.Items.Add(line);
            }
        }

        private void buttonExit_Click_1(object sender, EventArgs e)
        {
            Form Avtoriz = new Avtoriz();
            Avtoriz.Show();
            this.Hide();
        }
    }
}
