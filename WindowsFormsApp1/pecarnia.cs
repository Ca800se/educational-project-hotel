using autic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class pecarnia : UserControl
    {
        BASE database = new BASE();
        public pecarnia()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void pecarnia_Load(object sender, EventArgs e)
        {
            сreatecolum();
            RefreshDataGrid(dataGridViewpecarnia);
            dataGridViewpecarnia.ClearSelection();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            database.openConnection();



            var namewalkie = name.Text;
            if (string.IsNullOrEmpty(namewalkie))
            {

                MessageBox.Show("Напишите Наименование", "Ошибка!");
                return;

            }
            var kol_vo = kolvo.Text;
            if (string.IsNullOrEmpty(kol_vo))
            {

                MessageBox.Show("Напишите Количество", "Ошибка!");
                return;

            }
            var invnumber = inv.Text;
            if (string.IsNullOrEmpty(invnumber))
            {

                MessageBox.Show("Напишите Инвентарный номер", "Ошибка!");
                return;


            }
            var sernumber = ser.Text;
            if (string.IsNullOrEmpty(sernumber))
            {

                MessageBox.Show("Напишите Серийный номер", "Ошибка!");
                return;

            }
            var postavka = post.Text;
            if (string.IsNullOrEmpty(postavka))
            {

                MessageBox.Show("Напишите Поставщика", "Ошибка!");
                return;

            }
            var prices = price.Text;
            if (string.IsNullOrEmpty(prices))
            {

                MessageBox.Show("Напишите Стоимость", "Ошибка!");
                return;

            }
            else
            {
                var addQuery = $"insert into Компьютеры_периферия (Наименование,Количество_штук,Инвентарный_номер,Cерийный_номер,Поставщик,Стоимость) values ('{namewalkie}','{kol_vo}','{invnumber}','{sernumber}','{postavka}','{prices}')";
                var command = new SqlCommand(addQuery, database.GetConnection());
                command.ExecuteNonQuery();

                MessageBox.Show("Запись создана", "Успех!");

                database.closeConnection();

                RefreshDataGrid(dataGridViewpecarnia);
                dataGridViewpecarnia.ClearSelection();
            }
        }
        private void сreatecolum()
        {
            dataGridViewpecarnia.Columns.Add("ID", "ID");
            this.dataGridViewpecarnia.Columns["ID"].Visible = false;
            dataGridViewpecarnia.Columns.Add("Наименование", "Наименование");
            dataGridViewpecarnia.Columns.Add("Количество_штук", "Кол-во шт");
            dataGridViewpecarnia.Columns.Add("Инвентарный_номер", "Инв-Номер");
            dataGridViewpecarnia.Columns.Add("Cерийный_номер", "Сер-Номер");
            dataGridViewpecarnia.Columns.Add("Поставщик", "Поставщик");
            dataGridViewpecarnia.Columns.Add("Стоимость", "Стоимость");

        }
        private void ReadSingleRow(DataGridView dgw, IDataRecord record)
        {
            dgw.Rows.Add(record.GetInt32(0), record.GetString(1), record.GetString(2), record.GetString(3), record.GetString(4), record.GetString(5), record.GetString(6));
        }
        private void RefreshDataGrid(DataGridView dgw)
        {
            dgw.Rows.Clear();

            string queryString = $"select ID,Наименование,Количество_штук,Инвентарный_номер,Cерийный_номер,Поставщик,Стоимость from Компьютеры_периферия";

            SqlCommand command = new SqlCommand(queryString, database.GetConnection());

            database.openConnection();

            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                ReadSingleRow(dgw, reader);
            }
            reader.Close();
        }
        private int CellId()
        {
            int id = 0;

            if (dataGridViewpecarnia.SelectedCells.Count > 0)
            {
                int selectedrowindex = dataGridViewpecarnia.SelectedCells[0].RowIndex;
                DataGridViewRow selectedRow = dataGridViewpecarnia.Rows[selectedrowindex];
                id = Convert.ToInt32(selectedRow.Cells["ID"].Value);
            }
            return id;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (CellId() < 1)
            {

                MessageBox.Show("Выберите запись, которую хотите удалить", "Ошибка!");
                return;
            }


            string querystring = $"delete from Компьютеры_периферия where ID = '{CellId()}'";
            SqlCommand command = new SqlCommand(querystring, database.GetConnection());
            database.openConnection();
            command.ExecuteNonQuery();


            MessageBox.Show("Запись удалена!", "Успешно!");
            RefreshDataGrid(dataGridViewpecarnia);
            dataGridViewpecarnia.ClearSelection();
            return;
        }

        private void panel1_Click(object sender, EventArgs e)
        {
            dataGridViewpecarnia.ClearSelection();
        }

   
     

       
    }
}
