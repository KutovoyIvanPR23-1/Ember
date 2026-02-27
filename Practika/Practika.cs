using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace Practika
{
    public partial class Avtoriz : Form
    {
        private PictureBox[] pb;
        private string path = @"C:\puzzle\";
        Class1 class1 = new Class1();
        bool vis = true;
        public Avtoriz()
        {
            InitializeComponent();
            pb = new[] { pictureBox1, pictureBox2, pictureBox3, pictureBox4 };

            var rnd = new Random();
            var order = new[] { 1, 2, 3, 4 }.OrderBy(x => rnd.Next()).ToArray();

            for (int i = 0; i < 4; i++)
            {
                pb[i].Image = Image.FromFile(path + order[i] + ".jpg");
                pb[i].SizeMode = PictureBoxSizeMode.StretchImage;
                pb[i].Tag = order[i];
                pb[i].MouseClick += (s, e) => Swap((PictureBox)s);
            }
        }
        private void Swap(PictureBox clicked)
        {
            var first = pb.FirstOrDefault(p => p.BorderStyle == BorderStyle.Fixed3D);
            if (first == null) clicked.BorderStyle = BorderStyle.Fixed3D;
            else
            {
                (first.Image, clicked.Image) = (clicked.Image, first.Image);
                (first.Tag, clicked.Tag) = (clicked.Tag, first.Tag);
                first.BorderStyle = BorderStyle.None;
            }
        }
        private void Avtoriz_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
        private void vhod_Click_1(object sender, EventArgs e)
        {
            var loginUser = textBox1Login.Text;
            var passwordUser = textBox2Pasword.Text;

            SqlDataAdapter adapter = new SqlDataAdapter();
            DataTable table = new DataTable();

            string queryatring = $"select id_user, full_name, rol, login_user, password_user from Users where login_user = '{loginUser}' and password_user = '{passwordUser}' ";

            SqlCommand command = new SqlCommand(queryatring, class1.getConnection());

            adapter.SelectCommand = command;
            adapter.Fill(table);

            if (table.Rows.Count == 1)
            {
                
                switch (table.Rows[0]["rol"] as string)
                {
                    case "Kasir":
                        {
                            if (pb.All(p => (int)p.Tag == Array.IndexOf(pb, p) + 1))
                            {
                                MessageBox.Show("Вы успешно авторизовались!", "Авторизация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                Form Kassir = new Kassir();
                                Kassir.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Капча неправильная! Попробуйте снова.");
                            }
                            break;
                        }
                    case "Admin":
                        {
                            if (pb.All(p => (int)p.Tag == Array.IndexOf(pb, p) + 1))
                            {
                                MessageBox.Show("Вы успешно авторизовались!", "Авторизация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                Form Form1 = new Form1();
                                Form1.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Капча неправильная! Попробуйте снова.");
                            }
                            break;
                        }
                        
                }
            
            
                
            }
            else
            {
                MessageBox.Show("Такого аккаунта не сужествует!", "Аккаунта не сужествует!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void pictureBoxTrue_Click(object sender, EventArgs e)
        {
            //Демонстрация пароля
            textBox2Pasword.UseSystemPasswordChar = false;
            vis = false;
            pictureBoxTrue.Visible = false;
            pictureBoxFalse.Visible = true;
        }

        private void pictureBoxFalse_Click(object sender, EventArgs e)
        {
            //Скрытие пароля
            textBox2Pasword.UseSystemPasswordChar = true;
            vis = true;
            pictureBoxFalse.Visible = false;
            pictureBoxTrue.Visible = true;
        }

        private void Avtoriz_Load(object sender, EventArgs e)
        {

        }

        private void textBox1Login_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
    }
}
