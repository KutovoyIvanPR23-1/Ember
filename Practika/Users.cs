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
    public partial class Users : Form
    {
        private string connectionString = (@"Data Source=DESKTOP1488\SQLEXPRESS;Initial Catalog=EMBER;integrated Security=True");
        Class1 class1 = new Class1();
        int sectedRow;
        public Users()
        {
            InitializeComponent();
        }
        private void CreateColumns()
        {
            dataGridView1.Columns.Add("id_user", "id");
            dataGridView1.Columns.Add("full_name", "Имя");
            dataGridView1.Columns.Add("rol", "Роль");
            dataGridView1.Columns.Add("login_user", "Логин");
            dataGridView1.Columns.Add("password_user", "Пароль");
        }

        private void ReadSingRow(DataGridView dgw, IDataRecord record)
        {
            dgw.Rows.Add(record.GetInt32(0), record.GetString(1), record.GetString(2), record.GetString(3), record.GetString(4));
        }

        private void RefreshDataGrid(DataGridView dgw)
        {
            dgw.Rows.Clear();

            string a = $"select * from Users";

            SqlCommand command = new SqlCommand(a, class1.getConnection());
            class1.openConnection();
            SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                ReadSingRow(dgw, reader);
            }
            reader.Close();
        }
        private void Users_Load(object sender, EventArgs e)
        {
            CreateColumns();
            RefreshDataGrid(dataGridView1);
        }

        private void buttonqwdf_Click(object sender, EventArgs e)
        {
            Form Form1 = new Form1();
            Form1.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form Avtoriz = new Avtoriz();
            Avtoriz.Show();
            this.Hide();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            Form AddUsers = new AddUsers();
            AddUsers.Show();
            this.Hide();
        }

        private void buttonDel_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите запись для удаления!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id_user"].Value);
            DeleteUserFromDatabase(id);
        }
        private void DeleteUserFromDatabase(int userId)
        {
            string query = "DELETE FROM Users WHERE id_user = @Id";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", userId);

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Запись успешно удалена!", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CreateColumns();
                        RefreshDataGrid(dataGridView1);
                    }
                    else
                    {
                        MessageBox.Show("Запись не найдена в базе данных", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
