using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2027demoexam2
{
    public partial class Autor : Form
    {
        string conDb = "Host = localhost; Username = postgres; Password = 1402; Database = demoexamen2027";
        public void Aut()

        {
            using (NpgsqlConnection con = new NpgsqlConnection(conDb)) 
            { 
            con.Open();
            var sql = @"SELECT users.id, concat(fam,' ', nam,' ', otch), login, roles.roles
	FROM public.users
	join roles on roles.id = users.roles_fk
	where login = @log";
                using (var cmd = new NpgsqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("log", textBox1.Text);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            MessageBox.Show($"Успешный вход! Добро пожаловаловать {reader.GetString(1)}", $"Информация: Ваша роль: {reader.GetString(3)}", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Hide();
                            MainForm mainForm = new MainForm(reader.GetInt32(0), reader.GetString(1), reader.GetString(3));
                            mainForm.ShowDialog();
                            this.Close();
                     }
                        else
                        {
                            MessageBox.Show("Невершный логин", "Ошибка авторизации!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }


                }

            }

        }
        public Autor()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Aut();
        }

        
    }
}
