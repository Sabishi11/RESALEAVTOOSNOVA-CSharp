using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RESALEAVTOOSNOVA
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            SetupButton_1Style();
            this.KeyPreview = true;
            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                    this.Close();
            };


        }

        private void SetupButton_1Style()
        {
            // Настройка кнопки button1 (которая создана в дизайнере)

            // Убираем стандартную обводку
            button2.FlatAppearance.BorderSize = 0;

            // Добавляем обработчик Paint для кастомной обводки
            //button1.Paint += Button1_Paint;

            // Настройка цветов и шрифта
            button2.BackColor = ColorTranslator.FromHtml("#242424");
            button2.ForeColor = ColorTranslator.FromHtml("#FFFFFF");
            button2.Font = new Font("Arial", 14, FontStyle.Regular);
            button2.TabStop = false;

            // Цвета при наведении/нажатии
            button2.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#2D2D2D");
            button2.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml("#3D3D3D");

            // Добавить обработчик события клика
            button2.Click += Button1_Click;
        }

        // Добавить обработчик события клика

        private void Button1_Click(object sender, EventArgs e)
        {
            bool FullBox2 = textBox2 != null && !string.IsNullOrWhiteSpace(textBox2.Text);
            bool FullBox3 = textBox3 != null && !string.IsNullOrWhiteSpace(textBox3.Text);
            bool FullBox4 = textBox4 != null && !string.IsNullOrWhiteSpace(textBox4.Text);
            string a = "Пожалуйста введите имя пользователя";
            string b = "Cоздайте пароль";
            string c = "Введите Email";


            switch (FullBox2, FullBox3, FullBox4)
            {
                case (true, true, true):

                    break;

                case (true, true, false):
                    DialogResult result1 = MessageBox.Show(c,
                                     "Сообщение",
                                     MessageBoxButtons.OKCancel,
                                     MessageBoxIcon.Information);

                    if (result1 == DialogResult.OK)
                    {
                        // Пользователь нажал OK или Enter
                    }
                    else if (result1 == DialogResult.Cancel)
                    {
                        // Пользователь нажал Cancel или Escape
                    }
                    break;

                case (true, false, true):
                    DialogResult result2 = MessageBox.Show(b + "" + c,
                                     "Сообщение",
                                     MessageBoxButtons.OKCancel,
                                     MessageBoxIcon.Information);

                    if (result2 == DialogResult.OK)
                    {
                        // Пользователь нажал OK или Enter
                    }
                    else if (result2 == DialogResult.Cancel)
                    {
                        // Пользователь нажал Cancel или Escape
                    }
                    break;

                case (false, true, true):
                    DialogResult result3 = MessageBox.Show(a,
                                     "Сообщение",
                                     MessageBoxButtons.OKCancel,
                                     MessageBoxIcon.Information);

                    if (result3 == DialogResult.OK)
                    {
                        // Пользователь нажал OK или Enter
                    }
                    else if (result3 == DialogResult.Cancel)
                    {
                        // Пользователь нажал Cancel или Escape
                    }
                    break;

                case (true, false, false):
                    DialogResult result4 = MessageBox.Show(c + "" + b,
                                     "Сообщение",
                                     MessageBoxButtons.OKCancel,
                                     MessageBoxIcon.Information);

                    if (result4 == DialogResult.OK)
                    {
                        // Пользователь нажал OK или Enter
                    }
                    else if (result4 == DialogResult.Cancel)
                    {
                        // Пользователь нажал Cancel или Escape
                    }
                    break;

                case (false, true, false):
                    DialogResult result5 = MessageBox.Show(a + "" + c,
                                     "Сообщение",
                                     MessageBoxButtons.OKCancel,
                                     MessageBoxIcon.Information);

                    if (result5 == DialogResult.OK)
                    {
                        // Пользователь нажал OK или Enter
                    }
                    else if (result5 == DialogResult.Cancel)
                    {
                        // Пользователь нажал Cancel или Escape
                    }
                    break;

                case (false, false, true):
                    DialogResult result6 = MessageBox.Show(a + " " + b,
                                        "Сообщение",
                                        MessageBoxButtons.OKCancel,
                                        MessageBoxIcon.Information);

                    if (result6 == DialogResult.OK)
                    {
                        // Пользователь нажал OK или Enter
                        // Ваш код здесь...
                    }
                    else if (result6 == DialogResult.Cancel)
                    {
                        // Пользователь нажал Cancel или Escape
                        // Ваш код здесь...
                    }
                    break;

                case (false, false, false):
                    DialogResult result7 = MessageBox.Show(a + " " + b + " " + c,
                                     "Сообщение",
                                     MessageBoxButtons.OKCancel,
                                     MessageBoxIcon.Information);

                    if (result7 == DialogResult.OK)
                    {
                        // Пользователь нажал OK или Enter
                    }
                    else if (result7 == DialogResult.Cancel)
                    {
                        // Пользователь нажал Cancel или Escape
                    }
                    break;

            }
            // Ищем уже открытую форму
            Form1 existingForm = Application.OpenForms
                .Cast<Form>()
                .FirstOrDefault(form => form is Form1 && !form.IsDisposed) as Form1;

            if (existingForm != null)
            {
                // Форма уже существует - активируем её
                existingForm.BringToFront(); // Выводим на передний план
                existingForm.Focus();        // Даём фокус

                // Если форма свернута - разворачиваем
                if (existingForm.WindowState == FormWindowState.Minimized)
                {
                    existingForm.WindowState = FormWindowState.Normal;
                }
            }
            else
            {
                // Форма не открыта - создаём новую
                Form1 newForm = new Form1();
                newForm.Show();
            }


        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
