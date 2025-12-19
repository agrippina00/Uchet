using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form3 : Form
    {
        private BD db = new BD();

        public Form3()
        {
            InitializeComponent();
            LoadData();
            dataGridView1.CellClick += dataGridView1_CellClick;
            textBox1.TextChanged += textBox1_TextChanged;
        }

        // Загрузка данных в dataGridView1
        private void LoadData(string filter = "")
        {
            try
            {
                db.openConnection();
                string query = "SELECT * FROM sotr";
                if (!string.IsNullOrEmpty(filter))
                {
                    query += " WHERE Фамилия LIKE @filter";
                }
                SqlCommand command = new SqlCommand(query, db.getConnection());
                if (!string.IsNullOrEmpty(filter))
                {
                    command.Parameters.AddWithValue("@filter", "%" + filter + "%");
                }
                SqlDataAdapter adapter = new SqlDataAdapter(command);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                dataGridView1.DataSource = dataTable;
                // Скрываем столбец ID
                dataGridView1.Columns["ID"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}");
            }
            finally
            {
                db.closeConnection();
            }
        }

        // Поиск по фамилии
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            LoadData(textBox1.Text);
        }

        // Кнопка "Добавить строку"
        private void button1_Click(object sender, EventArgs e)
        {
            FormAddEdit addForm = new FormAddEdit();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadData(textBox1.Text);
            }
        }

        // Кнопка "Удалить строку"
        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value);
                try
                {
                    db.openConnection();
                    SqlCommand command = new SqlCommand(
                        "DELETE FROM sotr WHERE ID = @id",
                        db.getConnection()
                    );
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                    LoadData(textBox1.Text);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении записи: {ex.Message}");
                }
                finally
                {
                    db.closeConnection();
                }
            }
            else
            {
                MessageBox.Show("Выберите строку для удаления.");
            }
        }

        // Кнопка "Редактировать строку"
        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value);
                string familia = dataGridView1.CurrentRow.Cells["Фамилия"].Value.ToString();
                string imya = dataGridView1.CurrentRow.Cells["Имя"].Value.ToString();
                string otchestvo = dataGridView1.CurrentRow.Cells["Отчество"].Value.ToString();
                string dolzhnost = dataGridView1.CurrentRow.Cells["Должность"].Value.ToString();
                string login = dataGridView1.CurrentRow.Cells["Логин"].Value.ToString();
                int parol = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Пароль"].Value);

                FormAddEdit editForm = new FormAddEdit(id, familia, imya, otchestvo, dolzhnost, login, parol);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadData(textBox1.Text);
                }
            }
            else
            {
                MessageBox.Show("Выберите строку для редактирования.");
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Этот метод оставлен для возможного будущего использования
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // Очистка фильтра поиска
            textBox1.Clear();
            LoadData();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
