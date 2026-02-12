

using System;
using System.Drawing;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

namespace RESALEAVTOOSNOVA
{
    public partial class Form1 : Form
    {


        public Form1()
        {
            InitializeComponent();
            SetupButton_1Style();
            SetupButton_2Style();
            SetupButton_3Style();
            SetupButton_4Style();
            SetupButton_5Style();
            SetupButton_6Style();
            InitializeComponent();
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
            button1.FlatAppearance.BorderSize = 0;

            // Добавляем обработчик Paint для кастомной обводки
            //button1.Paint += Button1_Paint;

            // Настройка цветов и шрифта
            button1.BackColor = ColorTranslator.FromHtml("#242424");
            button1.ForeColor = ColorTranslator.FromHtml("#FFFFFF");
            button1.Font = new Font("Arial", 16, FontStyle.Bold);
            button1.TabStop = false;

            // Цвета при наведении/нажатии
            button1.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#2D2D2D");
            button1.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml("#3D3D3D");

            // Добавить обработчик события клика
            button1.Click += Button1_Click;
        }

        // Добавить обработчик события клика

        private void Button1_Click(object sender, EventArgs e)
        {
            Form2 existingForm2 = Application.OpenForms
               .Cast<Form>()
               .FirstOrDefault(form => form is Form2 && !form.IsDisposed) as Form2;

            if (existingForm2 != null)
            {
                // Форма уже существует - активируем её
                existingForm2.BringToFront(); // Выводим на передний план
                existingForm2.Focus();        // Даём фокус

                // Если форма свернута - разворачиваем
                if (existingForm2.WindowState == FormWindowState.Minimized)
                {
                    existingForm2.WindowState = FormWindowState.Normal;
                }
            }
            else
            {
                // Форма не открыта - создаём новую
                Form2 newForm = new Form2();
                newForm.Show();
            }
        }

        private void SetupButton_2Style()
        {
            // Настройка кнопки button1 (которая создана в дизайнере)

            // Убираем стандартную обводку
            button2.FlatAppearance.BorderSize = 0;

            // Добавляем обработчик Paint для кастомной обводки
            //button2.Paint += Button1_Paint;

            // Настройка цветов и шрифта
            button2.BackColor = ColorTranslator.FromHtml("#242424");
            button2.ForeColor = ColorTranslator.FromHtml("#FFFFFF");
            button2.Font = new Font("Arial", 16, FontStyle.Bold);
            button2.TabStop = false;

            // Цвета при наведении/нажатии
            button2.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#2D2D2D");
            button2.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml("#3D3D3D");
            button2.Click += Button2_Click;
        }

        // Добавить обработчик события клика
        private void Button2_Click(object sender, EventArgs e)
        {

            // Создаем экземпляр новой формы
            Form4 form4 = new Form4();
            // Показываем форму
            form4.Show();
        }

        private void SetupButton_3Style()
        {

            button3.FlatAppearance.BorderSize = 0;


            button3.BackColor = ColorTranslator.FromHtml("#242424");
            button3.ForeColor = ColorTranslator.FromHtml("#FFFFFF");
            button3.Font = new Font("Arial", 16, FontStyle.Bold);
            button3.TabStop = false;


            button3.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#2D2D2D");
            button3.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml("#3D3D3D");


            button3.Click += Button3_Click;
        }
        private void Button3_Click(object sender, EventArgs e)
        {

            // Создаем экземпляр новой формы
            Form3 form3 = new Form3();

            // Показываем форму
            form3.Show();
        }
        private void SetupButton_4Style()
        {

            button4.FlatAppearance.BorderSize = 0;




            button4.BackColor = ColorTranslator.FromHtml("#242424");
            button4.ForeColor = ColorTranslator.FromHtml("#FFFFFF");
            button4.Font = new Font("Arial", 16, FontStyle.Bold);
            button4.TabStop = false;


            button4.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#2D2D2D");
            button4.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml("#3D3D3D");


            button4.Click += Button4_Click;
        }
        private void Button4_Click(object sender, EventArgs e)
        {

            Form9 form9 = new Form9();

            // Показываем форму
            form9.Show();
        }

        private void SetupButton_5Style()
        {


            button5.FlatAppearance.BorderSize = 0;


            button5.BackColor = ColorTranslator.FromHtml("#242424");
            button5.ForeColor = ColorTranslator.FromHtml("#FFFFFF");
            button5.Font = new Font("Arial", 16, FontStyle.Bold);
            button5.TabStop = false;


            button5.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#2D2D2D");
            button5.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml("#3D3D3D");


            button5.Click += Button5_Click;
        }

        private void Button5_Click(object sender, EventArgs e)
        {
            Form10 form10 = new Form10();

            // Показываем форму
            form10.Show();
        }
        private void SetupButton_6Style()
        {

            button6.FlatAppearance.BorderSize = 0;


            button6.BackColor = ColorTranslator.FromHtml("#242424");
            button6.ForeColor = ColorTranslator.FromHtml("#FFFFFF");
            button6.Font = new Font("Arial", 16, FontStyle.Bold);
            button6.TabStop = false;


            button6.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#2D2D2D");
            button6.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml("#3D3D3D");


            button6.Click += Button6_Click;
        }

        private void Button6_Click(object sender, EventArgs e)
        {
            Form11 form11 = new Form11();

            // Показываем форму
            form11.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }
    }
}


        





