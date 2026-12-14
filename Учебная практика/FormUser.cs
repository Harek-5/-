using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Учебная_практика.DbAdminDataSetTableAdapters;
using System.Data.SqlClient;

namespace Учебная_практика
{
    public partial class FormUser : Form
    {
        public FormUser()
        {
            InitializeComponent();
        }

        // кнопка возвращает нас обратно на первую форму
        private void buttonExit_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        // кнопка, благодаря которой мы проверяем введенные данные и сохраняем их в таблицу на "Панели Админа"
        private void button2_Click(object sender, EventArgs e)
        {
            // Проверяет на заполненность полей
            if (string.IsNullOrWhiteSpace(textBoxName.Text) ||
                string.IsNullOrWhiteSpace(textBoxText.Text) ||
                string.IsNullOrWhiteSpace(textBoxRating.Text))
            {
                MessageBox.Show("Заполните имя, оценку и текст отзыва!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверяет дату, чтобы клиент не поставил отзыв на будущее число
            if (dateTimePicker1.Value.Date > DateTime.Today)
            {
                MessageBox.Show("Нельзя оставить отзыв на будущую дату!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверяет категории со списком
            if (string.IsNullOrWhiteSpace(comboBoxCategory.Text))
            {
                MessageBox.Show("Выберите категорию из списка!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Если категория не найдена, то показывает ошибку и сохранить соответственно !невозможно!
            int categoryId = GetCategoryId(comboBoxCategory.Text);
            if (categoryId == -1)
            {
                MessageBox.Show("Такой категории нет в списке!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверяет оценку для отзыва от 1 до 5
            if (!int.TryParse(textBoxRating.Text, out int rating) || rating < 1 || rating > 5)
            {
                MessageBox.Show("Оценка должна быть числом от 1 до 5!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Сохранение правильного отзыва в БД, после чего стирает введенные раннее данные на форме оставления отзыва
            try
            {
                string connStr = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\DbAdmin.mdf;Integrated Security=True";

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    string sql = @"INSERT INTO Reviews (Author, Date, CategoryId, Rating, Text) 
                       VALUES (@Author, @Date, @CategoryId, @Rating, @Text)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Author", textBoxName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Date", dateTimePicker1.Value.Date);
                        cmd.Parameters.AddWithValue("@CategoryId", categoryId);
                        cmd.Parameters.AddWithValue("@Rating", rating);
                        cmd.Parameters.AddWithValue("@Text", textBoxText.Text.Trim());

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Отзыв успешно добавлен!");
                textBoxName.Clear();
                textBoxText.Clear();
                textBoxRating.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message);
            }
        }

        // метод, что ищет ID категории по названию
        private int GetCategoryId(string categoryName)
        {
            string connStr = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\DbAdmin.mdf;Integrated Security=True;Database=DbAdmin";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT Id FROM Category WHERE Category = @Name", conn))
                {
                    cmd.Parameters.AddWithValue("@Name", categoryName);
                    object result = cmd.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : -1;
                }
            }
        }

        // запрет на цифры
        private void textBoxName_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Разрешает только эти знаки вместе с буквами
            string allowed = " .,!?-_:;\"'()";

            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && allowed.IndexOf(e.KeyChar) < 0)
            {
                e.Handled = true;
            }
        }
    }
}
