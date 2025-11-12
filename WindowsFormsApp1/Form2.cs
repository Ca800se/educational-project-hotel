using autic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form2 : MetroFramework.Forms.MetroForm
    {
        BASE database = new BASE();
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void buttonvxod_Click(object sender, EventArgs e)
        {
            var loguser = LoginField.Text;
            if (LoginField.Text.Length <= 0)
            {
                MessageBox.Show("Введите логин", "Ошибка!");
                return;
            }
            var passuser = PassField.Text;
            if (PassField.Text.Length <= 0)
            {
                MessageBox.Show("Введите пароль", "Ошибка!");
                return;

            }
            else
            {
                SqlDataAdapter adapter = new SqlDataAdapter();
                DataTable table = new DataTable();

                string querystring = $"select логин,пароль from Сотрудник where логин = '{loguser}' and пароль = '{passuser}'";

                SqlCommand command = new SqlCommand(querystring, database.GetConnection());


                adapter.SelectCommand = command;
                adapter.Fill(table);

                if (table.Rows.Count == 1)
                {
                    MessageBox.Show("Вы вошли в систему", "Успешно!");
                    menu1 menu1 = new menu1();
                    this.Hide();
                    menu1.ShowDialog();
                    this.Show();
                    LoginField.Clear();
                    PassField.Clear();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль", "Ошибка!");
                }
            }
        }
    }
}
