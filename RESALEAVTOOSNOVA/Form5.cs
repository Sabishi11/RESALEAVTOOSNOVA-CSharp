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
    public partial class Form5 : Form
    {
        private Panel scrollPanel;

        public Form5()
        {
            InitializeComponent();
            this.KeyPreview = true;
            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                    this.Close();
            };
        }
        public static void ShowForm()
        {
            new Form12().Show();
        }
        private async void pictureBox7_Click(object sender, EventArgs e)
        {
            await AnimatePictureBoxClick(pictureBox7, () =>
            {
                // Просто показываем немодальное окно
                new Form12().Show();
            });
        }

        private async void pictureBox8_Click(object sender, EventArgs e)
        {
            await AnimatePictureBoxClick(pictureBox8, () =>
            {
                new Form12().Show();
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
    
        private void Form5_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }
    }
}
