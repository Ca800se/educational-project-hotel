using autic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class specoborudovanie : UserControl
    {
        BASE database = new BASE();
        public specoborudovanie()
        {
            InitializeComponent();
        }

        private void Walkie_talkies_Load(object sender, EventArgs e)
        {
            сreatecolum();
            RefreshDataGrid(dataGridViewTALKIES);
            dataGridViewTALKIES.ClearSelection();
        }
        private void сreatecolum()
        {
            dataGridViewTALKIES.Columns.Add("ID", "ID");
            this.dataGridViewTALKIES.Columns["ID"].Visible = false;
            dataGridViewTALKIES.Columns.Add("Наименование", "Наименование");
            dataGridViewTALKIES.Columns.Add("Инвентарный_номер", "Инв-Номер");
            dataGridViewTALKIES.Columns.Add("Cерийный_номер", "Сер-Номер");
            dataGridViewTALKIES.Columns.Add("Поставщик", "Поставщик");
            dataGridViewTALKIES.Columns.Add("Стоимость", "Стоимость");
            dataGridViewTALKIES.Columns.Add("Количество", "Кол-во шт");

        }
        private void ReadSingleRow(DataGridView dgw, IDataRecord record)
        {
            dgw.Rows.Add(record.GetInt32(0), record.GetString(1), record.GetString(2),record.GetString(3), record.GetString(4), record.GetString(5), record.GetString(6));
        }
        private void RefreshDataGrid(DataGridView dgw)
        {
            dgw.Rows.Clear();

            string queryString = $"select ID,Наименование,Инвентарный_номер,Cерийный_номер,Поставщик,Стоимость,Количество from Спец_оборудование";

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

            if (dataGridViewTALKIES.SelectedCells.Count > 0)
            {
                int selectedrowindex = dataGridViewTALKIES.SelectedCells[0].RowIndex;
                DataGridViewRow selectedRow = dataGridViewTALKIES.Rows[selectedrowindex];
                id = Convert.ToInt32(selectedRow.Cells["ID"].Value);
            }
            return id;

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
            var kol_vo = kolvo.Text;
            if (string.IsNullOrEmpty(kol_vo))
            {

                MessageBox.Show("Напишите Количество", "Ошибка!");
                return;

            }
            else
            {
                var addQuery = $"insert into Спец_Оборудование (Наименование,Инвентарный_номер,Cерийный_номер,Поставщик,Стоимость,Количество) values ('{namewalkie}','{invnumber}','{sernumber}','{postavka}','{prices}','{kol_vo}')";
                var command = new SqlCommand(addQuery, database.GetConnection());
                command.ExecuteNonQuery();

                MessageBox.Show("Запись создана", "Успех!");

                database.closeConnection();

                RefreshDataGrid(dataGridViewTALKIES);
                dataGridViewTALKIES.ClearSelection();
            }
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (CellId() < 1)
            {

                MessageBox.Show("Выберите запись, которую хотите удалить", "Ошибка!");
                return;
            }


            string querystring = $"delete from Спец_Оборудование where ID = '{CellId()}'";
            SqlCommand command = new SqlCommand(querystring, database.GetConnection());
            database.openConnection();
            command.ExecuteNonQuery();

          
            MessageBox.Show("Запись удалена!", "Успешно!");
            RefreshDataGrid(dataGridViewTALKIES);
            dataGridViewTALKIES.ClearSelection();
            return;
           

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void panel1_MouseClick(object sender, MouseEventArgs e)
        {
            dataGridViewTALKIES.ClearSelection();
        }
    }
}
