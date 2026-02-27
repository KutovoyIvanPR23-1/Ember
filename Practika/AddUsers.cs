using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Practika
{
    public partial class AddUsers : Form
    {
        private string connectionString = (@"Data Source=DESKTOP1488\SQLEXPRESS;Initial Catalog=EMBER;integrated Security=True");
        public AddUsers()
        {
            InitializeComponent();
        }

        private void add_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxFIO.Text) ||
               string.IsNullOrWhiteSpace(comboBoxRol.Text) ||
               string.IsNullOrWhiteSpace(textBoxLogin.Text) ||
               string.IsNullOrWhiteSpace(textBoxPassword.Text))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string query = @"INSERT INTO Users (full_name, rol, login_user, password_user) 
                            VALUES (@FullName, @Role, @Login, @Password)";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Добавляем параметры (защита от SQL-инъекций)
                    command.Parameters.AddWithValue("@FullName", textBoxFIO.Text);
                    command.Parameters.AddWithValue("@Role", comboBoxRol.Text);
                    command.Parameters.AddWithValue("@Login", textBoxLogin.Text);
                    command.Parameters.AddWithValue("@Password", textBoxPassword.Text);

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Пользователь успешно добавлен!", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Очищаем поля после успешного добавления
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось добавить пользователя", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void ClearFields()
        {
            textBoxFIO.Text = "";
            comboBoxRol.Text = "";
            textBoxLogin.Text = "";
            textBoxPassword.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form Users = new Users();
            Users.Show();
            this.Hide();
        }
    }
}
