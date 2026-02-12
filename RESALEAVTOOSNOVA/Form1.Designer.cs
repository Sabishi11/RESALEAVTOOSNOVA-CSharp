namespace RESALEAVTOOSNOVA
{
    partial class Form1
    {
        
        private System.ComponentModel.IContainer components = null;

        
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }


        #region Windows Form Designer generated code
        private TableLayoutPanel mainLayout;

        private void InitializeResponsiveLayout()
        {
            mainLayout = new TableLayoutPanel();
            mainLayout.Dock = DockStyle.Fill;
            mainLayout.ColumnCount = 3;
            mainLayout.RowCount = 4;
            mainLayout.BackColor = Color.Transparent;

            // Настройка колонок
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20)); // Левая
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60)); // Центр
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20)); // Правая

            // Настройка строк
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 15)); // Шапка
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 10)); // Меню
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 65)); // Контент
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 10)); // Футер

            // Добавляем элементы в ячейки
            // Логотип
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            mainLayout.Controls.Add(pictureBox1, 0, 0);
            mainLayout.SetColumnSpan(pictureBox1, 1);

            // Кнопка Аккаунт
            button1.Dock = DockStyle.Fill;
            mainLayout.Controls.Add(button1, 2, 0);

            // Кнопка Автомобили
            button2.Dock = DockStyle.Fill;
            mainLayout.Controls.Add(button2, 1, 0);

            // Меню - создаем панель для кнопок меню
            FlowLayoutPanel menuPanel = new FlowLayoutPanel();
            menuPanel.Dock = DockStyle.Fill;
            menuPanel.FlowDirection = FlowDirection.LeftToRight;
            menuPanel.WrapContents = false;

            button3.Dock = DockStyle.Fill;
            button4.Dock = DockStyle.Fill;
            button5.Dock = DockStyle.Fill;
            button6.Dock = DockStyle.Fill;

            menuPanel.Controls.Add(button3);
            menuPanel.Controls.Add(button4);
            menuPanel.Controls.Add(button5);
            menuPanel.Controls.Add(button6);

            mainLayout.Controls.Add(menuPanel, 0, 1);
            mainLayout.SetColumnSpan(menuPanel, 3);
        }

           

          
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            // Центрируем по горизонтали
            pictureBox1.Left = ClientSize.Width / 2 - pictureBox1.Width / 2;
        }
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            pictureBox3 = new PictureBox();
            button4 = new Button();
            button5 = new Button();
            button2 = new Button();
            button6 = new Button();
            button3 = new Button();
            button1 = new Button();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox3
            // 
            pictureBox3.Anchor = AnchorStyles.None;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(95, 945);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(1249, 137);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 7;
            pictureBox3.TabStop = false;
            pictureBox3.Click += pictureBox3_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(36, 36, 36);
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.ForeColor = Color.White;
            button4.Location = new Point(529, 117);
            button4.Name = "button4";
            button4.Size = new Size(269, 64);
            button4.TabIndex = 3;
            button4.Text = "Покупателям";
            button4.UseVisualStyleBackColor = false;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(36, 36, 36);
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatStyle = FlatStyle.Flat;
            button5.ForeColor = Color.White;
            button5.Location = new Point(800, 117);
            button5.Name = "button5";
            button5.Size = new Size(269, 64);
            button5.TabIndex = 4;
            button5.Text = "Владельцам";
            button5.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(36, 36, 36);
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.ForeColor = Color.White;
            button2.Location = new Point(683, 51);
            button2.Name = "button2";
            button2.Size = new Size(500, 64);
            button2.TabIndex = 0;
            button2.Text = "Автомобили";
            button2.UseVisualStyleBackColor = false;
            // 
            // button6
            // 
            button6.BackColor = Color.FromArgb(36, 36, 36);
            button6.FlatAppearance.BorderSize = 0;
            button6.FlatStyle = FlatStyle.Flat;
            button6.ForeColor = Color.White;
            button6.Location = new Point(1070, 117);
            button6.Name = "button6";
            button6.Size = new Size(268, 64);
            button6.TabIndex = 5;
            button6.Text = "Контакты";
            button6.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(36, 36, 36);
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.ForeColor = Color.White;
            button3.Location = new Point(529, 52);
            button3.Name = "button3";
            button3.Size = new Size(152, 64);
            button3.TabIndex = 2;
            button3.Text = "О нас";
            button3.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.None;
            button1.BackColor = Color.FromArgb(36, 36, 36);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = Color.White;
            button1.Location = new Point(1184, 51);
            button1.Name = "button1";
            button1.Size = new Size(154, 64);
            button1.TabIndex = 0;
            button1.Text = "Аккаунт";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click_1;
            // 
            // pictureBox2
            // 
            pictureBox2.Anchor = AnchorStyles.None;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(0, 0);
            pictureBox2.Margin = new Padding(3, 2, 3, 2);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(1425, 640);
            pictureBox2.TabIndex = 8;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.None;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(95, 50);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1249, 134);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(24, 24, 24);
            ClientSize = new Size(1424, 1181);
            Controls.Add(button1);
            Controls.Add(button3);
            Controls.Add(button6);
            Controls.Add(button2);
            Controls.Add(pictureBox3);
            Controls.Add(button4);
            Controls.Add(button5);
            Controls.Add(pictureBox1);
            Controls.Add(pictureBox2);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private PictureBox pictureBox3;
        private Button button4;
        private Button button5;
        private Button button2;
        private Button button6;
        private Button button3;
        private Button button1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
    }
}
