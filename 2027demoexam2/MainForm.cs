using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;

namespace _2027demoexam2
{
    public partial class MainForm : Form
    {
        List<int> isSales = new List<int>();
        List<ProductControl> Products = new List<ProductControl>();
        public List<ClassSales> korzinka = new List<ClassSales>(); 
       
        string conDb = "Host = localhost; Username = postgres; Password = 1402; Database = demoexamen2027";
        public void Sales()
        {
            isSales.Clear();

            var con = new NpgsqlConnection(conDb);
            con.Open();
            var sql = @"select products.id from products
            except
            SELECT nameprod_fk
	        FROM public.orders
	        WHERE date_trunc('month', date_zakaz) = 
	        (select date_trunc('month',MAX(date_zakaz)) - interval '1 month' from orders)";
            var cmd = new NpgsqlCommand(sql, con);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                isSales.Add(reader.GetInt32(0));
            }
        }
        public void OutProd()

        {
            Products.Clear();
            Sales();
            flowLayoutPanel1.Controls.Clear();
            var con = new NpgsqlConnection(conDb);
            con.Open();
            var sql = @"SELECT products.id, cat.cat,  photo, nameprod, proizvod.proizvod, sostav, price, sum(stocks.colvoforzakaz), podcat.podct, opis
	FROM public.products
	join cat on cat.id = cat_fk
	join proizvod on proizvod.id = proiz_fk
	join stocks on nameprod_fk = products.id
	join podcat on podcat_fk = podcat.id
	group by products.id, cat.cat,  photo, nameprod, proizvod.proizvod, sostav, price, podcat.podct, opis";
            var cmd = new NpgsqlCommand(sql, con);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                ProductControl prod = new ProductControl()
                {
                    IdProd = reader.GetInt32(0),
                    Cat = reader.GetString(1),
                    Photo = reader.GetString(2),
                    NameProd = reader.GetString(3),
                    Proiz = reader.GetString(4),
                    Sostav = reader.GetString(5),
                    Price = reader.GetDecimal(6),
                    ColvoSklad = reader.GetInt32(7),
                    Podcat = reader.GetString(8),
                    Opis = reader.GetString(9)
                }
            ;
                if (isSales.Contains(prod.IdProd))

                {
                    prod.Price *= 0.75m;
                    prod.OldPrice = reader.GetDecimal(6);
                }
                prod.SetLab();
                flowLayoutPanel1.Controls.Add(prod);
                Products.Add(prod);
            }
        }
        public void SetSizeAndQuant(ClassSales sales)
        {
            korzinka.Add(sales);
        }
        public void CountSales()
        {
            if (korzinka.Count > 0)
            {
                label6.Visible = true;
                label6.Text = $"({korzinka.Count})";
            }
            else
            {
                label6.Visible = false;

            }
        }
        public void OutSales()
        {
            flowLayoutPanel1.Controls.Clear();
            for (int i = 0; i < korzinka.Count; i++)
            {
                foreach (ProductControl product in Products)
                {
                    if (product.IdProd == korzinka[i].IdProd)
                    {
                        ProductControl prodcardsales = new ProductControl()
                        {
                            IdProd = product.IdProd,
                            Cat = product.Cat,
                            Proiz = product.Proiz,
                            NameProd = product.NameProd,
                            Sostav = product.Sostav,
                            ColvoSklad = product.ColvoSklad,
                            Price = product.Price,
                            Photo = product.Photo,
                        };
                        prodcardsales.SetSizeAndQuant(korzinka[i].Razmer, korzinka[i].Colvo);
                        prodcardsales.SetLab();
                        flowLayoutPanel1.Controls.Add(prodcardsales);
                        break;
                    }
                }

            }

        }
        public string CatM = ""; // для метода поиска
        public void SearchAndSorting()
        {
            string searchText = textBox1.Text.Trim().ToLower();
            foreach (Control control in flowLayoutPanel1.Controls)
            {
                if (control is ProductControl card)
                {
                    bool matchesSearch = string.IsNullOrEmpty(searchText) || card.NameProd.ToLower().Contains(searchText);
                    bool mathesCategory = string.IsNullOrEmpty(CatM) || card.Cat.Equals(CatM);
                    card.Visible = matchesSearch && mathesCategory;
                }
            }

        }
        public int iduser;

        public string Role;
        public string FIO;
        public MainForm(int iduser, string Role, string Fio)
        {
            InitializeComponent();
            OutProd();
            label1.Text = Role;
            label2.Text = Fio;
            this.iduser = iduser;


        }


        private void button1_Click(object sender, EventArgs e)
        {
            OutProd();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            OutSales();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            CountSales();

        }


        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == 0)
            {
                CatM = "";
                SearchAndSorting();
            }
            else
            {
                CatM = comboBox1.SelectedItem.ToString();
                SearchAndSorting();
            }

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            var allCarda = flowLayoutPanel1.Controls.Cast<ProductControl>().ToList();
            if (comboBox2.SelectedIndex == 0)
            {
                allCarda = allCarda.OrderByDescending(x => x.Price).ToList();
            }
            else
            {
                allCarda = allCarda.OrderBy(x => x.Price).ToList();
            }
            for (int i = 0; i < allCarda.Count; i++)
            {
                flowLayoutPanel1.Controls.SetChildIndex(allCarda[i], i);
            }


        }
        public void InsertOrder()
        {
            int numberorder = 0;
            var con = new NpgsqlConnection(conDb);
            con.Open();
            var sql = @"select MAX(nomerzakaza)
                        from orders";  //получаем максимальный существующий номер заказа
            NpgsqlCommand  cmd = new NpgsqlCommand(sql, con);
            numberorder = (int)cmd.ExecuteScalar() + 1;
            con.Close();
            con.Open();
            NpgsqlTransaction tranc = con.BeginTransaction();
            string insertsql = @"INSERT INTO public.orders(
	 nomerzakaza, date_zakaz, users_fk, nameprod_fk, sizes_fk, colvozak, price)
	VALUES (@nomer, @data, @users, @prodid, (select id from public.sizes where sizes.sizes = @sizes), @colvo, @price);";
            NpgsqlCommand insertcmd = new NpgsqlCommand(insertsql, con, tranc);
            foreach (ProductControl sales in flowLayoutPanel1.Controls)
            { 
            insertcmd.Parameters.Clear();
                insertcmd.Parameters.AddWithValue("@nomer", numberorder);
                insertcmd.Parameters.AddWithValue("@data", DateTime.Now);
                insertcmd.Parameters.AddWithValue("@users", iduser);
                insertcmd.Parameters.AddWithValue("@prodid", sales.IdProd);
                insertcmd.Parameters.AddWithValue("@sizes", sales.Razmer);
                insertcmd.Parameters.AddWithValue("@colvo", sales.Colvo);
                insertcmd.Parameters.AddWithValue("@price", sales.Price + sales.Colvo);
                insertcmd.ExecuteNonQuery();

            }
            tranc.Commit();
            MessageBox.Show("Успешно оформлен заказ!", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            korzinka.Clear();
            CountSales();
            OutProd();
        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {
            SearchAndSorting();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            InsertOrder();
                }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            Autor autor = new Autor();
            autor.ShowDialog();
            this.Close();
        }

      
    }
}
