using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Учебная_практика
{
    public partial class FormAdmin : Form
    {
        public FormAdmin()
        {
            InitializeComponent();
        }

        // кнопка чтобы вернуться к первой форме
        private void buttonExit2_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void reviewsBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.reviewsBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.dbAdminDataSet);

        }

        private void FormAdmin_Load(object sender, EventArgs e)
        {
            this.categoryTableAdapter.Fill(this.dbAdminDataSet.Category);
            this.reviewsTableAdapter.Fill(this.dbAdminDataSet.Reviews);

            // Заполнение категорий(КомбоБокс)
            comboBoxCategory.Items.Clear();
            comboBoxCategory.Items.Add("Все категории");
            foreach (DataRow row in dbAdminDataSet.Category.Rows)
            {
                comboBoxCategory.Items.Add(row["Category"].ToString());
            }
            comboBoxCategory.SelectedIndex = 0;

            // Заполнение оценок(КомбоБокс)
            comboBoxReview.Items.Clear();
            comboBoxReview.Items.Add("Все оценки");
            for (int i = 1; i <= 5; i++)
            {
                comboBoxReview.Items.Add(i.ToString());
            }
            comboBoxReview.SelectedIndex = 0;

            UpdateAnalytics();
        }

        private void reviewsDataGridView_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }

        private void buttonSbros_Click(object sender, EventArgs e)
        {
            comboBoxCategory.SelectedIndex = 0; // Надпись - "Все категории"
            comboBoxReview.SelectedIndex = 0;   // Надпись - "Все оценки"

            // Это снимает фильтр
            dbAdminDataSet.Reviews.DefaultView.RowFilter = "";
        }

        private void comboBoxCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void comboBoxReview_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        // фильтрация для таблицы отзывов на Панели Админа, смотрит, что выбрано и показывает в таблице отзывы, которые подходят под эти условия
        private void ApplyFilter()
        {
            if (dbAdminDataSet.Reviews == null) return;

            string filter = "";

            // Фильтр по категории
            if (comboBoxCategory.SelectedIndex > 0)
            {
                string categoryName = comboBoxCategory.SelectedItem.ToString();
                int categoryId = GetCategoryId(categoryName); // Используется метод, что и в коде формы Пользователей
                if (categoryId != -1)
                    filter += $"CategoryId = {categoryId}";
            }

            // Фильтр по оценке
            if (comboBoxReview.SelectedIndex > 0)
            {
                if (filter != "") filter += " AND ";
                filter += $"Rating = {comboBoxReview.SelectedItem}";
            }

            // Применяется фильтр к Таблице(бд)
            DataView dv = dbAdminDataSet.Reviews.DefaultView;
            dv.RowFilter = filter;

            // Если не привязан фильтр(нормальный вид) к таблице, то привязывает
            reviewsDataGridView.DataSource = dv;
        }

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

        // мктод пересчитывает статистику по отзывам и обновляет вкладку "Аналитика"
        private void UpdateAnalytics()
        {
            if (dbAdminDataSet.Reviews == null || dbAdminDataSet.Reviews.Rows.Count == 0)
            {
                labelAllRating.Text = "Отзывов пока нет.";
                labelCategory.Text = "";
                dataGridViewAnalitika.DataSource = null;
                return;
            }

            var reviews = dbAdminDataSet.Reviews;

            // Общая средняя оценка и само количество отзывов
            double avgRating = reviews.Average(r => Convert.ToDouble(r["Rating"]));
            int count = reviews.Rows.Count;
            labelAllRating.Text = $"Общая средняя оценка: {avgRating:F2} из 5 (отзывов: {count})";

            // Средняя оценка по категориям
            var stats = reviews
                .GroupBy(r => r["CategoryId"])
                .Select(g => new
                {
                    CategoryId = (int)g.Key,
                    AvgRating = g.Average(r => Convert.ToDouble(r["Rating"]))
                });

            var lines = new List<string>();
            foreach (var s in stats)
            {
                // Нахождение названия категорий по Id
                var catRow = dbAdminDataSet.Category.FindById(s.CategoryId);
                string catName = catRow != null ? catRow["Category"].ToString() : s.CategoryId.ToString();
                lines.Add($"{catName}: {s.AvgRating:F2}");
            }
            labelCategory.Text = string.Join("\n", lines);

            // Сами плохие отзывы
            DataView badReviewsView = new DataView(reviews);
            badReviewsView.RowFilter = "Rating <= 3";
            badReviewsView.Sort = "Rating ASC"; // Самые плохие сверху, чтобы было видно, кто говнюк

            dataGridViewAnalitika.DataSource = badReviewsView;
        }

        // метод обновляет "Аналитику", после того как мы нажимаем на эту вкладку("Аналитика")
        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedTab == tabPage2)
            {
                UpdateAnalytics();
            }
        }
    }
}
