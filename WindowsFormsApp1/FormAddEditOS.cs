using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Globalization;

namespace WindowsFormsApp1
{
    public partial class FormAddEditOS : Form
    {
        private BD db = new BD();
        private int? id; // ID редактируемой записи (null для новой записи)

        public FormAddEditOS()
        {
            InitializeComponent();
            id = null; // Режим добавления
        }

        // Конструктор для редактирования
        public FormAddEditOS(int id, string nazvanie, string tip, int stoimost, DateTime dataPostuplenia, string mestoNahozhdeniya, string sostoyanie)
        {
            InitializeComponent();
            this.id = id;

            // Заполняем поля формы данными для редактирования
            textBox1.Text = nazvanie;
            textBox2.Text = tip;
            textBox3.Text = stoimost.ToString();
            textBox4.Text = dataPostuplenia.ToString("dd.MM.yyyy");
            textBox5.Text = mestoNahozhdeniya;
            textBox6.Text = sostoyanie;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nazvanie = textBox1.Text;
            string tip = textBox2.Text;
            int stoimost;
            DateTime dataPostuplenia;
            string mestoNahozhdeniya = textBox5.Text;
            string sostoyanie = textBox6.Text;

            try
            {
                // Проверка на корректность ввода стоимости
                if (!int.TryParse(textBox3.Text, out stoimost))
                {
                    MessageBox.Show("Некорректное значение стоимости.");
                    return;
                }

                // Проверка на корректность ввода даты
                if (!DateTime.TryParseExact(textBox4.Text, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dataPostuplenia))
                {
                    MessageBox.Show("Некорректный формат даты. Используйте формат dd.MM.yyyy.");
                    return;
                }

                db.openConnection();
                SqlCommand command;

                if (id.HasValue)
                {
                    // Редактирование существующей записи
                    command = new SqlCommand(
                        "UPDATE OS SET Название = @nazvanie, Тип = @tip, Стоимость = @stoimost, Дата_поступления = @dataPostuplenia, Место_нахождения = @mestoNahozhdeniya, Состояние = @sostoyanie WHERE ID_OS = @id",
                        db.getConnection()
                    );
                    command.Parameters.AddWithValue("@id", id.Value);
                }
                else
                {
                    // Добавление новой записи
                    command = new SqlCommand(
                        "INSERT INTO OS (Название, Тип, Стоимость, Дата_поступления, Место_нахождения, Состояние) VALUES (@nazvanie, @tip, @stoimost, @dataPostuplenia, @mestoNahozhdeniya, @sostoyanie)",
                        db.getConnection()
                    );
                }

                command.Parameters.AddWithValue("@nazvanie", nazvanie);
                command.Parameters.AddWithValue("@tip", tip);
                command.Parameters.AddWithValue("@stoimost", stoimost);
                command.Parameters.AddWithValue("@dataPostuplenia", dataPostuplenia);
                command.Parameters.AddWithValue("@mestoNahozhdeniya", mestoNahozhdeniya);
                command.Parameters.AddWithValue("@sostoyanie", sostoyanie);

                command.ExecuteNonQuery();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении данных: {ex.Message}");
            }
            finally
            {
                db.closeConnection();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
