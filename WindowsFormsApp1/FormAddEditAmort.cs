using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Globalization;

namespace WindowsFormsApp1
{
    public partial class FormAddEditAmort : Form
    {
        private BD db = new BD();
        private int? id; // ID редактируемой записи (null для новой записи)
        private DataTable osDataTable;

        public FormAddEditAmort()
        {
            InitializeComponent();
            id = null; // Режим добавления
            LoadOSData();
        }

        // Конструктор для редактирования
        public FormAddEditAmort(int id, DateTime dataNachisleniya, int summaAmortizatsii, int idOS)
        {
            InitializeComponent();
            this.id = id;

            // Заполняем поля формы данными для редактирования
            textBox1.Text = dataNachisleniya.ToString("dd.MM.yyyy");
            textBox2.Text = summaAmortizatsii.ToString();
            LoadOSData();
            comboBox1.SelectedValue = idOS;
        }

        // Загрузка данных из таблицы OS в comboBox1
        private void LoadOSData()
        {
            try
            {
                db.openConnection();
                SqlCommand command = new SqlCommand("SELECT ID_OS, Название, Стоимость FROM OS", db.getConnection());
                SqlDataAdapter adapter = new SqlDataAdapter(command);
                osDataTable = new DataTable();
                adapter.Fill(osDataTable);

                comboBox1.DataSource = osDataTable;
                comboBox1.DisplayMember = "Название";
                comboBox1.ValueMember = "ID_OS";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных из таблицы OS: {ex.Message}");
            }
            finally
            {
                db.closeConnection();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DateTime dataNachisleniya;
            int summaAmortizatsii;

            try
            {
                // Проверка на корректность ввода даты
                if (!DateTime.TryParseExact(textBox1.Text, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dataNachisleniya))
                {
                    MessageBox.Show("Некорректный формат даты. Используйте формат dd.MM.yyyy.");
                    return;
                }

                // Проверка на корректность ввода суммы амортизации
                if (!int.TryParse(textBox2.Text, out summaAmortizatsii))
                {
                    MessageBox.Show("Некорректное значение суммы амортизации.");
                    return;
                }

                // Получаем выбранный ID_OS из comboBox1
                int idOS = (int)comboBox1.SelectedValue;

                // Получаем стоимость из таблицы OS
                DataRowView selectedRow = comboBox1.SelectedItem as DataRowView;
                int osStoimost = Convert.ToInt32(selectedRow["Стоимость"]);

                // Рассчитываем остаточную стоимость
                int ostatochnayaStoimost = osStoimost - summaAmortizatsii;

                db.openConnection();
                SqlCommand command;

                if (id.HasValue)
                {
                    // Редактирование существующей записи
                    command = new SqlCommand(
                        "UPDATE Amort SET ID_OS = @idOS, Дата_начисления = @dataNachisleniya, Сумма_амортизации = @summaAmortizatsii WHERE ID_A = @id",
                        db.getConnection()
                    );
                    command.Parameters.AddWithValue("@id", id.Value);
                }
                else
                {
                    // Добавление новой записи
                    command = new SqlCommand(
                        "INSERT INTO Amort (ID_OS, Дата_начисления, Сумма_амортизации, Остаточная_стоимость) VALUES (@idOS, @dataNachisleniya, @summaAmortizatsii, @ostatochnayaStoimost)",
                        db.getConnection()
                    );
                }

                command.Parameters.AddWithValue("@idOS", idOS);
                command.Parameters.AddWithValue("@dataNachisleniya", dataNachisleniya);
                command.Parameters.AddWithValue("@summaAmortizatsii", summaAmortizatsii);
                command.Parameters.AddWithValue("@ostatochnayaStoimost", ostatochnayaStoimost);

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
