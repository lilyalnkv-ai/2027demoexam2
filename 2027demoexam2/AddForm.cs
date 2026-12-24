using Npgsql;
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
    public partial class AddForm : Form
    {
        public int IdProd;
        string conDb = "Host = localhost; Username = postgres; Password = 1402; Database = demoexamen2027";

    List<int> Colvo = new List<int>();

        public AddForm(ProductControl prod)

        {
            InitializeComponent();
            this.IdProd = prod.IdProd;
            labelNameprod.Text = "Наименование: " + prod.NameProd;
            labelProizvod.Text = "Производитель: " +prod.Proiz;
            labelCat.Text = "Категория: " + prod.Cat;
            labelPrice.Text = "Цена: " + prod.Price.ToString();
            labelSostav.Text = prod.Sostav;
            labelPodcat.Text = "Подкатегория: " + prod.Podcat; 
            labelOpis.Text = prod.Opis; 
            pictureBox1.ImageLocation = Path.Combine(Application.StartupPath, @"../../Properties", prod.Photo);
            SizeAndQuant();
            labelinforazmer.Visible = false;

        }
        void SizeAndQuant() 
        {
            var con = new NpgsqlConnection(conDb);
            con.Open();
            var sql = $@"SELECT sizes.sizes, colvoforzakaz
             FROM public.stocks
             JOIN public.sizes ON sizes.id = stocks.sizes_fk
                 WHERE nameprod_fk = {IdProd}";
            var cmd = new NpgsqlCommand(sql, con);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                comboBox1.Items.Add(reader.GetDecimal(0).ToString());
                Colvo.Add(reader.GetInt32(1)); 
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex >= 0)
            {
                labelinforazmer.Visible = false;
                numericUpDown1.Maximum = Colvo[comboBox1.SelectedIndex]; // макс = остаток
                numericUpDown1.Value = 0; // сбрасываем количество
                labelinforazmer.Text = $"Остатки на складе доступные для заказа: {numericUpDown1.Maximum}"; // текст инфо

            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ClassSales sales = new ClassSales(IdProd, Convert.ToDouble(comboBox1.SelectedItem),(int)numericUpDown1.Value);
            MainForm main = (MainForm)Application.OpenForms["MainForm"]; // находим главную форму
            main.SetSizeAndQuant(sales);
            main.CountSales();
            MessageBox.Show($"Успешно добавлен товар в корзину в размере {comboBox1.SelectedItem} в количестве: {numericUpDown1.Value} шт.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}
