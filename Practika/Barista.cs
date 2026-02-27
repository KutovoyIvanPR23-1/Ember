using System.Data;
using System.Data.SqlClient;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace Practika
{
    public partial class Kassir : Form
    {
        private string connectionString = (@"Data Source=DESKTOP1488\SQLEXPRESS;Initial Catalog=EMBER;integrated Security=True");
        DataSetDateTime date;
        int dayofweek;
        Class1 class1 = new Class1();
        public Kassir()
        {
            InitializeComponent();
            timer1.Start();
            
        }

        int Borsch = 0; int SupLapsha = 0; int SupGoroh = 0; int Harcho = 0; int Solyanka = 0; int Uha = 0; int Okroshka = 0; int Lagman = 0;
        int Pure = 0; int Ris = 0; int Mac = 0; int Grech = 0; int KarsGr = 0; int ZapKar = 0; int Ova = 0; int Kap = 0;

        int min = 0000;
        int max = 9999;
        Random chek = new Random();
        int a =0;



        private void timer1_Tick_1(object sender, EventArgs e)
        {
            labelTime.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");

        }
        //Выход из учётной записи
        private void buttonExit_Click(object sender, EventArgs e)
        {
            Form Avtoriz = new Avtoriz();
            Avtoriz.Show();
            this.Hide();
        }
        //-1 Борщ
        private void buttonMinBorsch_Click(object sender, EventArgs e)
        {
            Borsch--;
            textBoxKolBorsch.Text = $"{Borsch}";
        }
        //+1 Борщ
        private void buttonPlusBorsch_Click(object sender, EventArgs e)
        {
            Borsch++;
            textBoxKolBorsch.Text = $"{Borsch}";
        }
        //-1 Суп лапша
        private void buttonMinSupLapsha_Click(object sender, EventArgs e)
        {
            SupLapsha--;
            textBoxKolSupLapsha.Text = $"{SupLapsha}";
        }
        //+1 Суп лапша
        private void buttonPLusSupLapsha_Click(object sender, EventArgs e)
        {
            SupLapsha++;
            textBoxKolSupLapsha.Text = $"{SupLapsha}";
        }
        //-1 Суп гороховый
        private void buttonMinSupGoroh_Click(object sender, EventArgs e)
        {
            SupGoroh--;
            textBoxKolSupGoroh.Text = $"{SupGoroh}";
        }
        //+1 Суп гороховый
        private void buttonPlusSupGoroh_Click(object sender, EventArgs e)
        {
            SupGoroh++;
            textBoxKolSupGoroh.Text = $"{SupGoroh}";
        }
        //-1 Суп харчо
        private void buttonMinHarcho_Click(object sender, EventArgs e)
        {
            Harcho--;
            textBoxKolHarcho.Text = $"{Harcho}";
        }
        //+1 Суп харчо
        private void buttonPLusHarcho_Click(object sender, EventArgs e)
        {
            Harcho++;
            textBoxKolHarcho.Text = $"{Harcho}";
        }
        //-1 Солянка
        private void buttonMinSolyanka_Click(object sender, EventArgs e)
        {
            Solyanka--;
            textBoxKolSolyanka.Text = $"{Solyanka}";
        }
        //+1 Солянка
        private void buttonPlusSolyanka_Click(object sender, EventArgs e)
        {
            Solyanka++;
            textBoxKolSolyanka.Text = $"{Solyanka}";
        }
        //-1 Уха
        private void buttonMinUha_Click(object sender, EventArgs e)
        {
            Uha--;
            textBoxKolUha.Text = $"{Uha}";
        }
        //+1 Уха
        private void buttonPlusUha_Click(object sender, EventArgs e)
        {
            Uha++;
            textBoxKolUha.Text = $"{Uha}";
        }
        //-1 Окрошка
        private void buttonMinOkroshka_Click(object sender, EventArgs e)
        {
            Okroshka--;
            textBoxKolOkroshka.Text = $"{Okroshka}";
        }
        //+1 Окрошка
        private void buttonPlusOkroshka_Click(object sender, EventArgs e)
        {
            Okroshka++;
            textBoxKolOkroshka.Text = $"{Okroshka}";
        }
        //-1 Лагман
        private void buttonMinLagman_Click(object sender, EventArgs e)
        {
            Lagman--;
            textBoxKolLagman.Text = $"{Lagman}";
        }
        //+1 Лагман
        private void buttonPlusLagman_Click(object sender, EventArgs e)
        {
            Lagman++;
            textBoxKolLagman.Text = $"{Lagman}";
        }

        private void buttonMPure_Click(object sender, EventArgs e)
        {
            Pure--;
            textBoxPure.Text = $"{Pure}";
        }

        private void buttonPPure_Click(object sender, EventArgs e)
        {
            Pure++;
            textBoxPure.Text = $"{Pure}";
        }

        private void buttonMRis_Click(object sender, EventArgs e)
        {
            Ris--;
            textBoxRis.Text = $"{Ris}";
        }

        private void buttonRis_Click(object sender, EventArgs e)
        {
            Ris++;
            textBoxRis.Text = $"{Ris}";
        }

        private void buttonMMac_Click(object sender, EventArgs e)
        {
            Mac--;
            textBoxMac.Text = $"{Mac}";
        }

        private void buttonPMac_Click(object sender, EventArgs e)
        {
            Mac++;
            textBoxMac.Text = $"{Mac}";
        }

        private void buttonMGrech_Click(object sender, EventArgs e)
        {
            Grech--;
            textBoxGrech.Text = $"{Grech}";
        }

        private void buttonPGrech_Click(object sender, EventArgs e)
        {
            Grech++;
            textBoxGrech.Text = $"{Grech}";
        }

        private void buttonMKarsGr_Click(object sender, EventArgs e)
        {
            KarsGr--;
            textBoxKarsGr.Text = $"{KarsGr}";
        }

        private void buttonPKarsGr_Click(object sender, EventArgs e)
        {
            KarsGr++;
            textBoxKarsGr.Text = $"{KarsGr}";
        }

        private void buttonMZapKar_Click(object sender, EventArgs e)
        {
            ZapKar--;
            textBoxZapKar.Text = $"{ZapKar}";
        }

        private void buttonPZapKar_Click(object sender, EventArgs e)
        {
            ZapKar++;
            textBoxZapKar.Text = $"{ZapKar}";
        }

        private void buttonMOva_Click(object sender, EventArgs e)
        {
            Ova--;
            textBoxOva.Text = $"{Ova}";
        }

        private void buttonPOva_Click(object sender, EventArgs e)
        {
            Ova++;
            textBoxOva.Text = $"{Ova}";
        }

        private void buttonMKap_Click(object sender, EventArgs e)
        {
            Kap--;
            textBoxKap.Text = $"{Kap}";
        }

        private void buttonPKap_Click(object sender, EventArgs e)
        {
            Kap++;
            textBoxKap.Text = $"{Kap}";
        }

        private void buttonPrice_Click(object sender, EventArgs e)
        {
            //Если не выбраны бляда
            if (textBoxKolOkroshka.Text == "" && textBoxKolSupLapsha.Text == "" && textBoxKolBorsch.Text == "" && textBoxKolSupGoroh.Text == "" && textBoxKolSolyanka.Text == "" && textBoxKolLagman.Text == "" && textBoxKolUha.Text == "" && textBoxKolHarcho.Text == "" &&
                textBoxPure.Text == "" && textBoxRis.Text == "" && textBoxMac.Text == "" && textBoxGrech.Text == "" && textBoxKarsGr.Text == "" && textBoxZapKar.Text == "" && textBoxOva.Text == "" && textBoxKap.Text == "")
            {
                MessageBox.Show("Выберите блюдо", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            //если выбраны блюда
            else
            {
                int chekString = chek.Next(min, max);
                a = chekString;
                //Расчёт суммы
                int comp = ((int.Parse(labelPriceiRUTactio520B6SB.Text)) * Borsch + (int.Parse(labelPriceIRUTactio310H6SEA.Text)) * SupLapsha + (int.Parse(labelPriceBLOODYBDPCCH61C1.Text)) * SupGoroh + (int.Parse(labelPriceBLOODYBDPCRAB84V2.Text)) * Harcho + (int.Parse(labelPriceRaskat.Text)) * Solyanka + (int.Parse(labelPriceiRUTactio310H6GE.Text)) * Uha + (int.Parse(labelPriceBloodyBDPCCB76T2.Text)) * Okroshka + (int.Parse(labelPriceRaskatStrike520.Text)) * Lagman);
                //int gar = ((int.Parse(labelPrPure.Text)) * Pure + (int.Parse(labelPrRis.Text)) * Ris + (int.Parse(labelPrMac.Text)) * Mac + (int.Parse(labelPrGrech.Text)) * Grech + (int.Parse(labelPrKarsGr.Text)) * KarsGr + (int.Parse(labelPrZapKar.Text)) * ZapKar + (int.Parse(labelPrOva.Text)) * Ova + (int.Parse(labelPrKap.Text)) * Kap);
                int w = comp;
                textBoxPrice.Text = w.ToString();
                //Формирование чека
                
                textBoxChek.Text += "              " + "OOO 'Эмбер'" + Environment.NewLine;
                textBoxChek.Text += "               " + "Чек №" + " " + chekString + Environment.NewLine;
                textBoxChek.Text += "Название" + "                " + "Кол-во" + "  " + "Цена" + Environment.NewLine;
                textBoxChek.Text += "------------------------------------------" + Environment.NewLine;
                if (Borsch > 0)
                {
                    textBoxChek.Text += "iRU Tactio 520B6SB" + "-----" + Borsch.ToString() + "-----" + (int.Parse(labelPriceiRUTactio520B6SB.Text)) * Borsch + Environment.NewLine;
                    string query = "INSERT INTO chec (id_chek, type_of, price, full_name) VALUES (@id, @type, @price, @name)";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                     {
                      connection.Open();
                      using (SqlCommand command = new SqlCommand(query, connection))
                      {
                            command.Parameters.AddWithValue("@id", chekString);
                            command.Parameters.AddWithValue("@type", 1);
                            command.Parameters.AddWithValue("@price", 1);
                            command.Parameters.AddWithValue("@name", 2);
                            int rowsAffected = command.ExecuteNonQuery();
                      }
                     }
                    
                    
                }
                else
                {
                    textBoxChek.Text += "";
                }

                if (SupLapsha > 0)
                {
                    textBoxChek.Text += "IRU Tactio 310H6SEA" + "-----" + SupLapsha.ToString() + "-----" + (int.Parse(labelPriceIRUTactio310H6SEA.Text)) * SupLapsha + Environment.NewLine;
                    string query = "INSERT INTO chec (id_chek, type_of, price, full_name) VALUES (@id, @type, @price, @name)";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@id", chek);
                            command.Parameters.AddWithValue("@type", 3);
                            command.Parameters.AddWithValue("@price", 3);
                            command.Parameters.AddWithValue("@name", 2);
                            int rowsAffected = command.ExecuteNonQuery();
                        }
                    }
                }
                else
                {
                    textBoxChek.Text += "";
                }
                if (SupGoroh > 0)
                {
                    textBoxChek.Text += "BLOODY BD-PC CH61C1" + "---" + SupGoroh.ToString() + "---" + (int.Parse(labelPriceBLOODYBDPCCH61C1.Text)) * SupGoroh + Environment.NewLine;
                    string query = "INSERT INTO chec (id_chek, type_of, price, full_name) VALUES (@id, @type, @price, @name)";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@id", chek);
                            command.Parameters.AddWithValue("@type", 5);
                            command.Parameters.AddWithValue("@price", 5);
                            command.Parameters.AddWithValue("@name", 2);
                            int rowsAffected = command.ExecuteNonQuery();
                        }
                    }
                }
                else
                {
                    textBoxChek.Text += "";
                }
                if (Harcho > 0)
                {
                    textBoxChek.Text += "BLOODY BD-PC RAB84V2" + "---" + Harcho.ToString() + "---" + (int.Parse(labelPriceBLOODYBDPCRAB84V2.Text)) * Harcho + Environment.NewLine;
                    string query = "INSERT INTO chec (id_chek, type_of, price, full_name) VALUES (@id, @type, @price, @name)";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@id", chek);
                            command.Parameters.AddWithValue("@type", 7);
                            command.Parameters.AddWithValue("@price", 7);
                            command.Parameters.AddWithValue("@name", 2);
                            int rowsAffected = command.ExecuteNonQuery();
                        }
                    }
                }
                else
                {
                    textBoxChek.Text += "";
                }
                if (Solyanka > 0)
                {
                    textBoxChek.Text += "Raskat Standart 500" + "-----" + Solyanka.ToString() + "-----" + (int.Parse(labelPriceRaskat.Text)) * Solyanka + Environment.NewLine;
                    string query = "INSERT INTO chec (id_chek, type_of, price, full_name) VALUES (@id, @type, @price, @name)";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@id", chek);
                            command.Parameters.AddWithValue("@type", 2);
                            command.Parameters.AddWithValue("@price", 2);
                            command.Parameters.AddWithValue("@name", 2);
                            int rowsAffected = command.ExecuteNonQuery();
                        }
                    }
                }
                else
                {
                    textBoxChek.Text += "";
                }
                if (Uha > 0)
                {
                    textBoxChek.Text += "iRU Tactio 310H6GE" + "-----" + Uha.ToString() + "-----" + (int.Parse(labelPriceiRUTactio310H6GE.Text)) * Uha + Environment.NewLine;
                    string query = "INSERT INTO chec (id_chek, type_of, price, full_name) VALUES (@id, @type, @price, @name)";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@id", chek);
                            command.Parameters.AddWithValue("@type", 4);
                            command.Parameters.AddWithValue("@price", 4);
                            command.Parameters.AddWithValue("@name", 2);
                            int rowsAffected = command.ExecuteNonQuery();
                        }
                    }
                }
                else
                {
                    textBoxChek.Text += "";
                }
                if (Okroshka > 0)
                {
                    textBoxChek.Text += "Bloody BD-PC CB76T2" + "---" + Okroshka.ToString() + "---" + (int.Parse(labelPriceBloodyBDPCCB76T2.Text)) * Okroshka + Environment.NewLine;
                    string query = "INSERT INTO chec (id_chek, type_of, price, full_name) VALUES (@id, @type, @price, @name)";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@id", chek);
                            command.Parameters.AddWithValue("@type", 6);
                            command.Parameters.AddWithValue("@price", 6);
                            command.Parameters.AddWithValue("@name", 2);
                            int rowsAffected = command.ExecuteNonQuery();
                        }
                    }
                }
                else
                {
                    textBoxChek.Text += "";
                }
                if (Lagman > 0)
                {
                    textBoxChek.Text += "Raskat Strike 520" + "-------" + Lagman.ToString() + "-----" + (int.Parse(labelPriceRaskatStrike520.Text)) * Lagman + Environment.NewLine;
                    string query = "INSERT INTO chec (id_chek, type_of, price, full_name) VALUES (@id, @type, @price, @name)";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@id", chek);
                            command.Parameters.AddWithValue("@type", 8);
                            command.Parameters.AddWithValue("@price", 8);
                            command.Parameters.AddWithValue("@name", 2);
                            int rowsAffected = command.ExecuteNonQuery();
                        }
                    }
                }
                else
                {
                    textBoxChek.Text += "";
                }
                if (Pure > 0)
                {
                    textBoxChek.Text += "Пюре" + "---------" + Pure.ToString() + "-----------" + (int.Parse(labelPrPure.Text)) * Pure + Environment.NewLine;
                }
                else
                {
                    textBoxChek.Text += "";
                }
                if (Ris > 0)
                {
                    textBoxChek.Text += "Рис" + "---------" + Ris.ToString() + "-----------" + (int.Parse(labelPrRis.Text)) * Ris + Environment.NewLine;
                }
                else
                {
                    textBoxChek.Text += "";
                }
                if (Mac > 0)
                {
                    textBoxChek.Text += "Макароны" + "---------" + Mac.ToString() + "-----------" + (int.Parse(labelPrMac.Text)) * Mac + Environment.NewLine;
                }
                else
                {
                    textBoxChek.Text += "";
                }
                if (Grech > 0)
                {
                    textBoxChek.Text += "Гречка" + "---------" + Grech.ToString() + "-----------" + (int.Parse(labelPrGrech.Text)) * Grech + Environment.NewLine;
                }
                else
                {
                    textBoxChek.Text += "";
                }
                if (KarsGr > 0)
                {
                    textBoxChek.Text += "Картофель с грибами" + "---------" + KarsGr.ToString() + "-----------" + (int.Parse(labelPrKarsGr.Text)) * KarsGr + Environment.NewLine;
                }
                else
                {
                    textBoxChek.Text += "";
                }
                if (ZapKar > 0)
                {
                    textBoxChek.Text += "Картофель зап." + "---------" + ZapKar.ToString() + "-----------" + (int.Parse(labelPrZapKar.Text)) * ZapKar + Environment.NewLine;
                }
                else
                {
                    textBoxChek.Text += "";
                }
                if (Ova > 0)
                {
                    textBoxChek.Text += "Оващи гриль" + "---------" + Ova.ToString() + "-----------" + (int.Parse(labelPrOva.Text)) * Ova + Environment.NewLine;
                }
                else
                {
                    textBoxChek.Text += "";
                }
                if (Kap > 0)
                {
                    textBoxChek.Text += "Капуста туш." + "---------" + Kap.ToString() + "-----------" + (int.Parse(labelPrKap.Text)) * Kap + Environment.NewLine;
                }
                else
                {
                    textBoxChek.Text += "";
                }               
                textBoxChek.Text += "------------------------------------------" + Environment.NewLine;
                textBoxChek.Text += "Сумма" + "------------" + textBoxPrice.Text + Environment.NewLine;
                textBoxChek.Text += "Время" + "------------" + labelTime.Text + Environment.NewLine;
            }
        }

        private void buttonOplatit_Click(object sender, EventArgs e)
        {
            if (textBoxOplacheno.Text == "")
            {
                MessageBox.Show("Внесите деньги", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (Convert.ToInt32(textBoxOplacheno.Text) < Convert.ToInt32(textBoxPrice.Text))
            {
                MessageBox.Show("Внесена не достаточная сумма денег", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                textBoxSdacha.Text = (int.Parse(textBoxOplacheno.Text) - int.Parse(textBoxPrice.Text)).ToString();
            }

            //Сохранение чека
            var chekString = chek.Next(min, max);
            string filePath = $"C:\\Users\\ivang\\Downloads\\Кутовой\\Practika\\bin\\Debug\\net8.0-windows\\Chek№"+ a + ".txt";
            using (StreamWriter writer = new StreamWriter(filePath, append: true))
            {
                writer.WriteLine(textBoxChek.Text);
                writer.WriteLine(new string('=', 40));

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBoxChek.Text = textBoxKolOkroshka.Text = textBoxKolSupLapsha.Text = textBoxKolBorsch.Text = textBoxKolSupGoroh.Text = textBoxKolSolyanka.Text = textBoxKolLagman.Text = textBoxKolUha.Text = textBoxKolHarcho.Text = textBoxOplacheno.Text = textBoxPrice.Text = textBoxSdacha.Text = " ";
            textBoxPure.Text = textBoxRis.Text = textBoxMac.Text = textBoxGrech.Text = textBoxKarsGr.Text = textBoxZapKar.Text = textBoxOva.Text = textBoxKap.Text = " ";            
            Borsch = SupLapsha = SupGoroh = Harcho = Solyanka = Uha = Okroshka = Lagman = 0;
            Pure = Ris = Mac = Grech = KarsGr = ZapKar = Ova = Kap = 0;           
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            labelTime.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
            label10.Text = DateTime.Now.DayOfWeek.ToString(""); 
        }
        
        private void LoadPrice()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT price FROM Comp WHERE type_of = 'iRU Tactio 520B6SB'";
                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                object result = command.ExecuteScalar();
                labelPriceiRUTactio520B6SB.Text = $"{result.ToString()} ";
            }
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT price FROM Comp WHERE type_of = 'Raskat Standart 500'";
                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                object result = command.ExecuteScalar();
                labelPriceRaskat.Text = $"{result.ToString()} ";
            }
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT price FROM Comp WHERE type_of = 'IRU Tactio 310H6SEA'";
                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                object result = command.ExecuteScalar();
                labelPriceIRUTactio310H6SEA.Text = $"{result.ToString()} ";
            }
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT price FROM Comp WHERE type_of = 'iRU Tactio 310H6GE'";
                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                object result = command.ExecuteScalar();
                labelPriceiRUTactio310H6GE.Text = $"{result.ToString()} ";
            }
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT price FROM Comp WHERE type_of = 'BLOODY BD-PC CH61C1'";
                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                object result = command.ExecuteScalar();
                labelPriceBLOODYBDPCCH61C1.Text = $"{result.ToString()} ";
            }
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT price FROM Comp WHERE type_of = 'Bloody BD-PC CB76T2'";
                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                object result = command.ExecuteScalar();
                labelPriceBloodyBDPCCB76T2.Text = $"{result.ToString()} ";
            }
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT price FROM Comp WHERE type_of = 'BLOODY BD-PC RAB84V2'";
                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                object result = command.ExecuteScalar();
                labelPriceBLOODYBDPCRAB84V2.Text = $"{result.ToString()} ";
            }
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT price FROM Comp WHERE type_of = 'Raskat Strike 520'";
                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                object result = command.ExecuteScalar();
                labelPriceRaskatStrike520.Text = $"{result.ToString()} ";
            }
        }
        private void Barista_Load(object sender, EventArgs e)
        {
            LoadPrice();
            label10.Text = DateTime.Now.DayOfWeek.ToString("G");
        }

        private void timer1_Tick_2(object sender, EventArgs e)
        {
            labelTime.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
            label10.Text = DateTime.Now.DayOfWeek.ToString("");

        }
        private void textBoxKarsGr_TextChanged(object sender, EventArgs e)
        {

        }

        private void panelBarista_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBoxKolSolyanka_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxKolLagman_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBoxSkidka_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void tabPage5_Click(object sender, EventArgs e)
        {

        }

        private void tabControlBarista_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lableName_Click(object sender, EventArgs e)
        {

        }

        private void labelPrise_Click(object sender, EventArgs e)
        {

        }

        private void labelOplacheno_Click(object sender, EventArgs e)
        {

        }

        private void labelSdacha_Click(object sender, EventArgs e)
        {

        }

        private void textBoxPrice_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxOplacheno_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxSdacha_TextChanged(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void textBoxChek_TextChanged(object sender, EventArgs e)
        {

        }

        private void labelTime_Click(object sender, EventArgs e)
        {

        }

        private void labelSoc_Click(object sender, EventArgs e)
        {

        }

        private void labelCola_Click(object sender, EventArgs e)
        {

        }

        private void labelPrCola_Click(object sender, EventArgs e)
        {

        }

        private void textBoxCola_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxTea_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxKom_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxSoc_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxFan_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxSpr_TextChanged(object sender, EventArgs e)
        {

        }

        private void labelPrTea_Click(object sender, EventArgs e)
        {

        }

        private void labelPrKom_Click(object sender, EventArgs e)
        {

        }

        private void labelPrSoc_Click(object sender, EventArgs e)
        {

        }

        private void labelPrFan_Click(object sender, EventArgs e)
        {

        }

        private void labelPrSpr_Click(object sender, EventArgs e)
        {

        }

        private void labelTea_Click(object sender, EventArgs e)
        {

        }

        private void labelKom_Click(object sender, EventArgs e)
        {

        }

        private void labelFan_Click(object sender, EventArgs e)
        {

        }

        private void labelSpr_Click(object sender, EventArgs e)
        {

        }

        private void label123_Click(object sender, EventArgs e)
        {

        }

        private void label125_Click(object sender, EventArgs e)
        {

        }

        private void label126_Click(object sender, EventArgs e)
        {

        }

        private void label127_Click(object sender, EventArgs e)
        {

        }

        private void label129_Click(object sender, EventArgs e)
        {

        }

        private void label130_Click(object sender, EventArgs e)
        {

        }

        private void tabPageCoffee_Click(object sender, EventArgs e)
        {

        }

        private void labelBorsch_Click(object sender, EventArgs e)
        {

        }

        private void labelPriceBorsch_Click(object sender, EventArgs e)
        {
            
            
        }

        private void textBoxKolBorsch_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxKolOkroshka_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxKolUha_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxKolHarcho_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxKolSupGoroh_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxKolSupLapsha_TextChanged(object sender, EventArgs e)
        {

        }

        private void labelPriceLagman_Click(object sender, EventArgs e)
        {

        }

        private void labelPriceOkroshka_Click(object sender, EventArgs e)
        {

        }

        private void labelPriceUha_Click(object sender, EventArgs e)
        {

        }

        private void labelPriceSolyanka_Click(object sender, EventArgs e)
        {

        }

        private void labelPriceHarcho_Click(object sender, EventArgs e)
        {

        }

        private void labelPriceSupGoroh_Click(object sender, EventArgs e)
        {

        }

        private void labelPriceSupLapsha_Click(object sender, EventArgs e)
        {

        }

        private void labelLagman_Click(object sender, EventArgs e)
        {

        }

        private void labelOkroshka_Click(object sender, EventArgs e)
        {

        }

        private void labelUha_Click(object sender, EventArgs e)
        {

        }

        private void labelSolyanka_Click(object sender, EventArgs e)
        {

        }

        private void labelSupHarcho_Click(object sender, EventArgs e)
        {

        }

        private void labelSupGoroh_Click(object sender, EventArgs e)
        {

        }

        private void labelSupLapsha_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void labelPure_Click(object sender, EventArgs e)
        {

        }

        private void labelPrPure_Click(object sender, EventArgs e)
        {

        }

        private void textBoxPure_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxKap_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxOva_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxZapKar_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxGrech_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxMac_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxRis_TextChanged(object sender, EventArgs e)
        {

        }

        private void labelPrKap_Click(object sender, EventArgs e)
        {

        }

        private void labelPrOva_Click(object sender, EventArgs e)
        {

        }

        private void labelPrZapKar_Click(object sender, EventArgs e)
        {

        }

        private void labelPrKarsGr_Click(object sender, EventArgs e)
        {

        }

        private void labelPrGrech_Click(object sender, EventArgs e)
        {

        }

        private void labelPrMac_Click(object sender, EventArgs e)
        {

        }

        private void labelPrRis_Click(object sender, EventArgs e)
        {

        }

        private void labelKap_Click(object sender, EventArgs e)
        {

        }

        private void labelOva_Click(object sender, EventArgs e)
        {

        }

        private void labelZapKar_Click(object sender, EventArgs e)
        {

        }

        private void labelKarsGr_Click(object sender, EventArgs e)
        {

        }

        private void labelGrech_Click(object sender, EventArgs e)
        {

        }

        private void labelMac_Click(object sender, EventArgs e)
        {

        }

        private void labelRis_Click(object sender, EventArgs e)
        {

        }

        private void label51_Click(object sender, EventArgs e)
        {

        }

        private void label52_Click(object sender, EventArgs e)
        {

        }

        private void label53_Click(object sender, EventArgs e)
        {

        }

        private void label54_Click(object sender, EventArgs e)
        {

        }

        private void label55_Click(object sender, EventArgs e)
        {

        }

        private void label56_Click(object sender, EventArgs e)
        {

        }

        private void label57_Click(object sender, EventArgs e)
        {

        }

        private void label58_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox13_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox14_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox15_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox16_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox17_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox18_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox19_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox20_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox21_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox22_Click(object sender, EventArgs e)
        {

        }

        private void label20_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void label18_Click(object sender, EventArgs e)
        {

        }
    }
}




