using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Security.AccessControl;
using Word = Microsoft.Office.Interop.Word;

namespace Practika
{
    public partial class Menu : Form
    {
        private string connectionString = (@"Data Source=DESKTOP1488\SQLEXPRESS;Initial Catalog=EMBER;integrated Security=True");
        Class1 class1 = new Class1();
        int sectedRow;
        public Menu()
        {
            InitializeComponent();
        }

        private void CreateColumns()
        {
            dataGridView1.Columns.Add("id", "id");
            dataGridView1.Columns.Add("id_chek", "Чек");
            dataGridView1.Columns.Add("type_of", "Название");
            dataGridView1.Columns.Add("price", "Цена");
            dataGridView1.Columns.Add("full_name", "Имя");
        }

        private void ReadSingRow(DataGridView dgw, IDataRecord record)
        {
            dgw.Rows.Add(record.GetInt32(0), record.GetInt32(1), record.GetInt32(2), record.GetInt32(3), record.GetInt32(4));
        }

        private void RefreshDataGrid(DataGridView dgw)
        {
            dgw.Rows.Clear();

            string a = $"select * from Q";

            SqlCommand command = new SqlCommand(a, class1.getConnection());
            class1.openConnection();
            SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                ReadSingRow(dgw, reader);
            }
            reader.Close();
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

        private void Menu_Load(object sender, EventArgs e)
        {
            CreateColumns();
            RefreshDataGrid(dataGridView1);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                GenerateWordDocument();
                MessageBox.Show("Документ успешно создан!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void GenerateWordDocument()
        {
            // Получаем данные из базы
            string query = "SELECT type_of, price FROM Comp ORDER BY cotegory ";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                // Создаем Word-документ
                Word.Application wordApp = new Word.Application();
                Word.Document doc = wordApp.Documents.Add();

                // Делаем Word видимым
                wordApp.Visible = true;

                // Добавляем заголовок
                Word.Paragraph title = doc.Paragraphs.Add();
                title.Range.Text = "Каталог товаров";
                title.Range.Font.Name = "Times New Roman";
                title.Range.Font.Size = 16;
                title.Range.Font.Bold = 1;
                title.Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;
                title.Range.InsertParagraphAfter();

                // Добавляем пустую строку
                Word.Paragraph space = doc.Paragraphs.Add();
                space.Range.InsertParagraphAfter();

                // Создаем таблицу для данных
                Word.Table table = doc.Tables.Add(
                    doc.Paragraphs.Add().Range,
                    1,  // Начальное количество строк (заголовок)
                    2   // Количество колонок
                );

                // Настраиваем таблицу
                table.Borders.Enable = 1;
                table.Range.Font.Name = "Times New Roman";
                table.Range.Font.Size = 12;

                // Заголовки таблицы
                table.Cell(1, 1).Range.Text = "Название товара";
                table.Cell(1, 2).Range.Text = "Цена (руб.)";

                // Форматируем заголовки
                table.Rows[1].Range.Font.Bold = 1;
                table.Rows[1].Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;

                int rowIndex = 2; // Начинаем с 2 строки (после заголовка)

                // Заполняем таблицу данными
                while (reader.Read())
                {
                    // Добавляем новую строку в таблицу
                    table.Rows.Add();

                    // Название блюда слева
                    table.Cell(rowIndex, 1).Range.Text = reader["type_of"].ToString();
                    table.Cell(rowIndex, 1).Range.ParagraphFormat.Alignment =
                        Word.WdParagraphAlignment.wdAlignParagraphLeft;

                    // Цена справа
                    table.Cell(rowIndex, 2).Range.Text = reader["price"].ToString();
                    table.Cell(rowIndex, 2).Range.ParagraphFormat.Alignment =
                        Word.WdParagraphAlignment.wdAlignParagraphRight;

                    rowIndex++;
                }

                reader.Close();

                // Настраиваем ширину колонок
                table.Columns[1].PreferredWidth = wordApp.CentimetersToPoints(12); // Широкая колонка для названия
                table.Columns[2].PreferredWidth = wordApp.CentimetersToPoints(4);  // Узкая колонка для цены

                // Сохраняем документ
                string fileName = $"Каталог товаров.docx";
                string filePath = System.IO.Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    fileName);

                doc.SaveAs2(filePath);

                
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            CreateColumns();
            RefreshDataGrid(dataGridView1);
        }
    }
}
