using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // Устанавливаем подсказки в текстбоксах
            textBox1.Text = "Логин";
            textBox1.ForeColor = System.Drawing.Color.Gray;
            textBox1.Enter += RemovePlaceholderLogin;
            textBox1.Leave += SetPlaceholderLogin;
            textBox2.Text = "Пароль";
            textBox2.ForeColor = System.Drawing.Color.Gray;
            textBox2.Enter += RemovePlaceholderPassword;
            textBox2.Leave += SetPlaceholderPassword;
            textBox2.PasswordChar = '\0';
        }

        // Удаляем подсказку "Логин" при клике на textBox1
        private void RemovePlaceholderLogin(object sender, EventArgs e)
        {
            if (textBox1.Text == "Логин")
            {
                textBox1.Text = "";
                textBox1.ForeColor = System.Drawing.Color.Black;
            }
        }

        // Возвращаем подсказку "Логин", если textBox1 пуст
        private void SetPlaceholderLogin(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                textBox1.Text = "Логин";
                textBox1.ForeColor = System.Drawing.Color.Gray;
            }
        }

        // Удаляем подсказку "Пароль" при клике на textBox2
        private void RemovePlaceholderPassword(object sender, EventArgs e)
        {
            if (textBox2.Text == "Пароль")
            {
                textBox2.Text = "";
                textBox2.ForeColor = System.Drawing.Color.Black;
                textBox2.PasswordChar = '*';
            }
        }

        // Возвращаем подсказку "Пароль", если textBox2 пуст
        private void SetPlaceholderPassword(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                textBox2.Text = "Пароль";
                textBox2.ForeColor = System.Drawing.Color.Gray;
                textBox2.PasswordChar = '\0';
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string login = textBox1.Text;
            string password = textBox2.Text;

            // Проверяем, что текстбоксы не содержат подсказок
            if (login == "Логин" || string.IsNullOrWhiteSpace(login) ||
                password == "Пароль" || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Пожалуйста, введите логин и пароль!");
                return;
            }

            string role = CheckUser(login, password);

            if (role != null)
            {
                if (role == "Администратор")
                {
                    Form2 form2 = new Form2();
                    form2.Show();
                    this.Hide();
                }
                else if (role == "Бухгалтер")
                {
                    Form5 form5 = new Form5();
                    form5.Show();
                    this.Hide();
                }
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!");
            }
        }

        private string CheckUser(string login, string password)
        {
            BD db = new BD();
            try
            {
                db.openConnection();
                SqlCommand command = new SqlCommand(
                    "SELECT Должность FROM sotr WHERE [Логин] = @login AND [Пароль] = @password",
                    db.getConnection()
                );
                command.Parameters.AddWithValue("@login", login);
                command.Parameters.AddWithValue("@password", password);

                object result = command.ExecuteScalar();

                if (result != null)
                {
                    string dolzhnost = result.ToString();
                    // Определяем роль на основе должности
                    if (dolzhnost.Contains("администратор") || dolzhnost.Contains("Администратор"))
                    {
                        return "Администратор";
                    }
                    else if (dolzhnost.Contains("бухгалтер") || dolzhnost.Contains("Бухгалтер"))
                    {
                        return "Бухгалтер";
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при проверке пользователя: {ex.Message}");
                return null;
            }
            finally
            {
                db.closeConnection();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
