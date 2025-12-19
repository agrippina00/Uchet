using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form4 : Form
    {
        private BD db = new BD();

        public Form4()
        {
            InitializeComponent();
            LoadData();
            textBox1.TextChanged += textBox1_TextChanged;
        }

        // Загрузка данных в dataGridView1
        private void LoadData(string filter = "")
        {
            try
            {
                db.openConnection();
                string query = "SELECT * FROM OS";
                if (!string.IsNullOrEmpty(filter))
                {
                    query += " WHERE Название LIKE @filter";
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
                // Скрываем столбец ID_OS
                if (dataGridView1.Columns.Contains("ID_OS"))
                {
                    dataGridView1.Columns["ID_OS"].Visible = false;
                }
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

        // Поиск по названию
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            LoadData(textBox1.Text);
        }

        // Кнопка "Добавить строку"
        private void button1_Click(object sender, EventArgs e)
        {
            FormAddEditOS addForm = new FormAddEditOS();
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
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID_OS"].Value);
                try
                {
                    db.openConnection();
                    SqlCommand command = new SqlCommand(
                        "DELETE FROM OS WHERE ID_OS = @id",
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
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID_OS"].Value);
                string nazvanie = dataGridView1.CurrentRow.Cells["Название"].Value.ToString();
                string tip = dataGridView1.CurrentRow.Cells["Тип"].Value.ToString();
                int stoimost = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Стоимость"].Value);
                DateTime dataPostuplenia = Convert.ToDateTime(dataGridView1.CurrentRow.Cells["Дата_поступления"].Value);
                string mestoNahozhdeniya = dataGridView1.CurrentRow.Cells["Место_нахождения"].Value.ToString();
                string sostoyanie = dataGridView1.CurrentRow.Cells["Состояние"].Value.ToString();

                FormAddEditOS editForm = new FormAddEditOS(id, nazvanie, tip, stoimost, dataPostuplenia, mestoNahozhdeniya, sostoyanie);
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

        // Кнопка "Очистить фильтр"
        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            LoadData();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
