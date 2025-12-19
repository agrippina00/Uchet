using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form6 : Form
    {
        private BD db = new BD();

        public Form6()
        {
            InitializeComponent();
            LoadData();
        }

        // Загрузка данных в dataGridView1
        private void LoadData()
        {
            try
            {
                db.openConnection();
                SqlCommand command = new SqlCommand(@"
                    SELECT
                        a.ID_A,
                        a.ID_OS,
                        a.Дата_начисления,
                        a.Сумма_амортизации,
                        (o.Стоимость - a.Сумма_амортизации) AS Остаточная_стоимость
                    FROM Amort a
                    JOIN OS o ON a.ID_OS = o.ID_OS", db.getConnection());

                SqlDataAdapter adapter = new SqlDataAdapter(command);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                dataGridView1.DataSource = dataTable;
                // Скрываем столбец ID_A
                if (dataGridView1.Columns.Contains("ID_A"))
                {
                    dataGridView1.Columns["ID_A"].Visible = false;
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

        // Кнопка "Добавить строку"
        private void button1_Click(object sender, EventArgs e)
        {
            FormAddEditAmort addForm = new FormAddEditAmort();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        // Кнопка "Удалить строку"
        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID_A"].Value);
                try
                {
                    db.openConnection();
                    SqlCommand command = new SqlCommand(
                        "DELETE FROM Amort WHERE ID_A = @id",
                        db.getConnection()
                    );
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                    LoadData();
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
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID_A"].Value);
                int idOS = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID_OS"].Value);
                DateTime dataNachisleniya = Convert.ToDateTime(dataGridView1.CurrentRow.Cells["Дата_начисления"].Value);
                int summaAmortizatsii = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Сумма_амортизации"].Value);

                FormAddEditAmort editForm = new FormAddEditAmort(id, dataNachisleniya, summaAmortizatsii, idOS);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                }
            }
            else
            {
                MessageBox.Show("Выберите строку для редактирования.");
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
