namespace _2027demoexam2
{
    partial class ProductControl
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.labelNameProd = new System.Windows.Forms.Label();
            this.labelCat = new System.Windows.Forms.Label();
            this.labelSostav = new System.Windows.Forms.Label();
            this.labelOldPrice = new System.Windows.Forms.Label();
            this.labelPrice = new System.Windows.Forms.Label();
            this.labelColvoSklad = new System.Windows.Forms.Label();
            this.labelRazmer = new System.Windows.Forms.Label();
            this.labelColvo = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // labelNameProd
            // 
            this.labelNameProd.Location = new System.Drawing.Point(213, 18);
            this.labelNameProd.Name = "labelNameProd";
            this.labelNameProd.Size = new System.Drawing.Size(306, 37);
            this.labelNameProd.TabIndex = 1;
            this.labelNameProd.Text = "Наименование/Производитель";
            // 
            // labelCat
            // 
            this.labelCat.AutoSize = true;
            this.labelCat.Location = new System.Drawing.Point(213, 55);
            this.labelCat.Name = "labelCat";
            this.labelCat.Size = new System.Drawing.Size(73, 18);
            this.labelCat.TabIndex = 2;
            this.labelCat.Text = "Категория";
            // 
            // labelSostav
            // 
            this.labelSostav.Location = new System.Drawing.Point(213, 101);
            this.labelSostav.Name = "labelSostav";
            this.labelSostav.Size = new System.Drawing.Size(306, 64);
            this.labelSostav.TabIndex = 3;
            this.labelSostav.Text = "Состав";
            // 
            // labelOldPrice
            // 
            this.labelOldPrice.AutoSize = true;
            this.labelOldPrice.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Strikeout, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelOldPrice.Location = new System.Drawing.Point(741, 106);
            this.labelOldPrice.Name = "labelOldPrice";
            this.labelOldPrice.Size = new System.Drawing.Size(85, 18);
            this.labelOldPrice.TabIndex = 4;
            this.labelOldPrice.Text = "Старая цена";
            // 
            // labelPrice
            // 
            this.labelPrice.AutoSize = true;
            this.labelPrice.Location = new System.Drawing.Point(741, 79);
            this.labelPrice.Name = "labelPrice";
            this.labelPrice.Size = new System.Drawing.Size(41, 18);
            this.labelPrice.TabIndex = 5;
            this.labelPrice.Text = "Цена";
            // 
            // labelColvoSklad
            // 
            this.labelColvoSklad.AutoSize = true;
            this.labelColvoSklad.Location = new System.Drawing.Point(213, 78);
            this.labelColvoSklad.Name = "labelColvoSklad";
            this.labelColvoSklad.Size = new System.Drawing.Size(147, 18);
            this.labelColvoSklad.TabIndex = 6;
            this.labelColvoSklad.Text = "Количество на складе";
            // 
            // labelRazmer
            // 
            this.labelRazmer.AutoSize = true;
            this.labelRazmer.Location = new System.Drawing.Point(525, 136);
            this.labelRazmer.Name = "labelRazmer";
            this.labelRazmer.Size = new System.Drawing.Size(55, 18);
            this.labelRazmer.TabIndex = 7;
            this.labelRazmer.Text = "Размер";
            // 
            // labelColvo
            // 
            this.labelColvo.AutoSize = true;
            this.labelColvo.Location = new System.Drawing.Point(641, 135);
            this.labelColvo.Name = "labelColvo";
            this.labelColvo.Size = new System.Drawing.Size(82, 18);
            this.labelColvo.TabIndex = 8;
            this.labelColvo.Text = "Количество";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::_2027demoexam2.Properties.Resources.picture;
            this.pictureBox1.Location = new System.Drawing.Point(16, 18);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(176, 143);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(178)))), ((int)(((byte)(175)))));
            this.button1.Location = new System.Drawing.Point(528, 13);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(139, 28);
            this.button1.TabIndex = 9;
            this.button1.Text = "Просмотр";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Red;
            this.button2.Location = new System.Drawing.Point(687, 13);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(139, 28);
            this.button2.TabIndex = 10;
            this.button2.Text = "Удалить";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // ProductControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.labelColvo);
            this.Controls.Add(this.labelRazmer);
            this.Controls.Add(this.labelColvoSklad);
            this.Controls.Add(this.labelPrice);
            this.Controls.Add(this.labelOldPrice);
            this.Controls.Add(this.labelSostav);
            this.Controls.Add(this.labelCat);
            this.Controls.Add(this.labelNameProd);
            this.Controls.Add(this.pictureBox1);
            this.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Name = "ProductControl";
            this.Size = new System.Drawing.Size(864, 184);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label labelNameProd;
        private System.Windows.Forms.Label labelCat;
        private System.Windows.Forms.Label labelSostav;
        private System.Windows.Forms.Label labelOldPrice;
        private System.Windows.Forms.Label labelPrice;
        private System.Windows.Forms.Label labelColvoSklad;
        private System.Windows.Forms.Label labelRazmer;
        private System.Windows.Forms.Label labelColvo;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}
