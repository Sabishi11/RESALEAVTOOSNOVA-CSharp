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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
            this.KeyPreview = true;
            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                    this.Close();
            };
        }

        
        private async void pictureBox1_Click(object sender, EventArgs e)
        {
            await AnimatePictureBoxClick(pictureBox1, () =>
            {
                Form5 newForm = new Form5();
                newForm.Show();
            });
        }

        private async void pictureBox2_Click(object sender, EventArgs e)
        {
            await AnimatePictureBoxClick(pictureBox2, () =>
            {
                Form6 newForm = new Form6();
                newForm.Show();
            });
        }
        private async void pictureBox3_Click(object sender, EventArgs e)
        {
            await AnimatePictureBoxClick(pictureBox3, () =>
            {
                Form7 newForm = new Form7();
                newForm.Show();
            });
        }
        private async void pictureBox4_Click(object sender, EventArgs e)
        {
            await AnimatePictureBoxClick(pictureBox4, () =>
            {
                Form8 newForm = new Form8();
                newForm.Show();
            });
        }

        // Общий метод для анимации нажатия PictureBox
        private async Task AnimatePictureBoxClick(PictureBox pictureBox, Action actionAfterAnimation)
        {
            // Сохраняем оригинальные размеры и позицию
            Size originalSize = pictureBox.Size;
            Point originalLocation = pictureBox.Location;

            // Эффект нажатия - уменьшение на 5%
            pictureBox.Size = new Size(
                (int)(originalSize.Width * 0.95),
                (int)(originalSize.Height * 0.95)
            );

            // Смещаем для сохранения центра
            pictureBox.Location = new Point(
                originalLocation.X + (int)(originalSize.Width * 0.025),
                originalLocation.Y + (int)(originalSize.Height * 0.025)
            );

            // Ждем 100ms для эффекта нажатия
            await Task.Delay(100);

            // Возвращаем оригинальные размеры и позицию
            pictureBox.Size = originalSize;
            pictureBox.Location = originalLocation;

            // Маленькая задержка перед открытием формы
            await Task.Delay(50);

            // Выполняем действие после анимации
            actionAfterAnimation?.Invoke();
        }
    }
    }

