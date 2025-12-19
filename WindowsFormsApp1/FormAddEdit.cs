using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class FormAddEdit : Form
    {
        private BD db = new BD();
        private int? id; // ID редактируемой записи (null для новой записи)

        public FormAddEdit()
        {
            InitializeComponent();
            id = null; // Режим добавления
        }

        // Конструктор для редактирования
        public FormAddEdit(int id, string familia, string imya, string otchestvo, string dolzhnost, string login, int parol)
        {
            InitializeComponent();
            this.id = id;

            // Заполняем поля формы данными для редактирования
            textBox1.Text = familia;
            textBox2.Text = imya;
            textBox3.Text = otchestvo;
            textBox4.Text = dolzhnost;
            textBox5.Text = login;
            textBox6.Text = parol.ToString();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            string familia = textBox1.Text;
            string imya = textBox2.Text;
            string otchestvo = textBox3.Text;
            string dolzhnost = textBox4.Text;
            string login = textBox5.Text;
            int parol = int.Parse(textBox6.Text);

            try
            {
                db.openConnection();
                SqlCommand command;

                if (id.HasValue)
                {
                    // Редактирование существующей записи
                    command = new SqlCommand(
                        "UPDATE sotr SET Фамилия = @familia, Имя = @imya, Отчество = @otchestvo, Должность = @dolzhnost, Логин = @login, Пароль = @parol WHERE ID = @id",
                        db.getConnection()
                    );
                    command.Parameters.AddWithValue("@id", id.Value);
                }
                else
                {
                    // Добавление новой записи
                    command = new SqlCommand(
                        "INSERT INTO sotr (Фамилия, Имя, Отчество, Должность, Логин, Пароль) VALUES (@familia, @imya, @otchestvo, @dolzhnost, @login, @parol)",
                        db.getConnection()
                    );
                }

                command.Parameters.AddWithValue("@familia", familia);
                command.Parameters.AddWithValue("@imya", imya);
                command.Parameters.AddWithValue("@otchestvo", otchestvo);
                command.Parameters.AddWithValue("@dolzhnost", dolzhnost);
                command.Parameters.AddWithValue("@login", login);
                command.Parameters.AddWithValue("@parol", parol);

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

        private void button5_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
