using System;
using System.Data.SqlClient;

namespace WindowsFormsApp1
{
    internal class BD
    {
        // Исправленная строка подключения с указанием базы данных "ychet"
        SqlConnection sqlConnection = new SqlConnection(
            @"Data Source=(localdb)\MSSQLLocalDB;
      Initial Catalog=ychet;
      Integrated Security=True;"
        // Уменьшен таймаут для тестирования
            );

        public void openConnection()
        {
            try
            {
                if (sqlConnection.State == System.Data.ConnectionState.Closed)
                {
                    sqlConnection.Open();
                    Console.WriteLine("Подключение к базе данных успешно!");
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"Ошибка подключения к базе данных: {ex.Message}");
                throw;  // Передача исключения дальше для обработки в вызывающем коде
            }
        }

        public void closeConnection()
        {
            try
            {
                if (sqlConnection.State == System.Data.ConnectionState.Open)
                {
                    sqlConnection.Close();
                    Console.WriteLine("Подключение к базе данных закрыто.");
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"Ошибка при закрытии подключения: {ex.Message}");
                throw;
            }
        }

        public SqlConnection getConnection()
        {
            return sqlConnection;
        }
    }
}
