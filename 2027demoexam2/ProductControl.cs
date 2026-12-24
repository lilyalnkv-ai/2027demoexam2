using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2027demoexam2
{
    public partial class ProductControl : UserControl
    {
        public int IdProd;
        public string NameProd;
        public string Proiz;
        public string Cat;
        public string Sostav;
        public double Razmer;
        public int Colvo;
        public int ColvoSklad;
        public decimal Price;
        public decimal OldPrice;
        public string Opis;
        public string Podcat;
        public string Photo;

        public void SetLab()
        {
            labelNameProd.Text = $"{NameProd}|{Proiz}";
            labelCat.Text = "Категория: " + Cat;
            labelSostav.Text = "Состав: " + Sostav;
            
            if (OldPrice != 0)
            {
                labelOldPrice.Visible = true;
                labelOldPrice.Text = OldPrice.ToString() + "руб.";
                labelPrice.Text = Decimal.Round(Price, 2).ToString() + "руб \nСкидка25%";
                labelPrice.ForeColor = Color.Red;
            }
            else
            {
                labelOldPrice.Visible = false;
                labelPrice.Text = Price.ToString() + "руб.";
            }
            labelColvoSklad.Text = ColvoSklad > 5 ? "Товаров на складе: много" : "Товаров на складе: много";
            if (ColvoSklad <= 3) this.BackColor = ColorTranslator.FromHtml("#FF8080");
            pictureBox1.ImageLocation = Path.Combine(Application.StartupPath,@"../../Properties", Photo);
        }

        public void SetSizeAndQuant(double Razmer, int Colvo)
        { 
            button1.Visible = false; 
            button2.Visible = true; 
            labelColvo.Visible = true; 
            labelRazmer.Visible = true; 
            this.Razmer = Razmer; 
            this.Colvo = Colvo; 
            labelColvo.Text = "Количество:" + Colvo.ToString() + "шт.";
            labelRazmer.Text = "Размер: " + Razmer.ToString();
       
        }

        public ProductControl()
        {
            InitializeComponent();
            labelColvo.Visible = false;
            labelRazmer.Visible = false;
        }

        private void button1_Click(object sender, EventArgs e) // по кнопке просмотр переход к товарам
        {
            AddForm addForm = new AddForm(this);
            addForm.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e) // удаление товара из корзинки
        {
            MainForm main = (MainForm)Application.OpenForms["MainForm"];
            main.korzinka.RemoveAt(this.Parent.Controls.IndexOf(this));
            this.Parent.Controls.Remove(this);
            main.CountSales();
        }
    }
}
