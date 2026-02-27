using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Practika
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form Avtoriz = new Avtoriz();
            Avtoriz.Show();
            this.Hide();
        }

        private void buttonqwdf_Click(object sender, EventArgs e)
        {
            Form FormAdmin = new FormAdmin();
            FormAdmin.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form Menu = new Menu();
            Menu.Show();
            this.Hide();
        }
        private void buttonUsers_Click(object sender, EventArgs e)
        {
            Form Users = new Users();
            Users.Show();
            this.Hide();
        }
    }
}
