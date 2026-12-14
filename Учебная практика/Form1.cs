using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Учебная_практика
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // кнопка переносит нас на форму для отзывов
        private void buttonUser_Click(object sender, EventArgs e)
        {
            FormUser formUs = new FormUser();
            formUs.Show();
            this.Hide();
        }

        // проверка пароля и переход по кнопке на панель админа
        private void buttonAdmin_Click(object sender, EventArgs e)
        {
            string correctPassword = "admin123"; // сам пароль админа

            if (textBoxAdmin.Text == correctPassword)
            {
                // Если пароль верный, то нас перекидывает на др. форму
                FormAdmin formAd = new FormAdmin();
                formAd.Show();
                this.Hide();
            }
            else // Если не верный пароль, то вылетает окошко, что мы неправильно ввели пароль
            {
                MessageBox.Show("Неправильно введен пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxAdmin.Clear();
                textBoxAdmin.Focus();
            }
        }
    }
}
