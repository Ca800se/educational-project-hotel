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
    public partial class perustr : UserControl
    {
        BASE database = new BASE();
        public perustr()
        {
            InitializeComponent();
        }

        private void perustr_Load(object sender, EventArgs e)
        {
            сreatecolum();
            RefreshDataGrid(dataGridViewperust);
            dataGridViewperust.ClearSelection();

        }
        private void сreatecolum()
        {
            dataGridViewperust.Columns.Add("ID", "ID");
            this.dataGridViewperust.Columns["ID"].Visible = false;
            dataGridViewperust.Columns.Add("Наименование", "Наименование");
            dataGridViewperust.Columns.Add("Количество_штук", "Кол-во шт");
            dataGridViewperust.Columns.Add("Инвентарный_номер", "Инв-Номер");
            dataGridViewperust.Columns.Add("Cерийный_номер", "Сер-Номер");
            dataGridViewperust.Columns.Add("Поставщик", "Поставщик");
            dataGridViewperust.Columns.Add("Стоимость", "Стоимость");

        }
        private void ReadSingleRow(DataGridView dgw, IDataRecord record)
        {
            dgw.Rows.Add(record.GetInt32(0), record.GetString(1), record.GetString(2), record.GetString(3), record.GetString(4), record.GetString(5), record.GetString(6));
        }
        private void RefreshDataGrid(DataGridView dgw)
        {
            dgw.Rows.Clear();

            string queryString = $"select ID,Наименование,Количество_штук,Инвентарный_номер,Cерийный_номер,Поставщик,Стоимость from [Телекоммуникационое оборудование]";

            SqlCommand command = new SqlCommand(queryString, database.GetConnection());

            database.openConnection();

            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                ReadSingleRow(dgw, reader);
            }
            reader.Close();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private int CellId()
        {
            int id = 0;

            if (dataGridViewperust.SelectedCells.Count > 0)
            {
                int selectedrowindex = dataGridViewperust.SelectedCells[0].RowIndex;
                DataGridViewRow selectedRow = dataGridViewperust.Rows[selectedrowindex];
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


            string querystring = $"delete from [Телекоммуникационое оборудование] where ID = '{CellId()}'";
            SqlCommand command = new SqlCommand(querystring, database.GetConnection());
            database.openConnection();
            command.ExecuteNonQuery();


            MessageBox.Show("Запись удалена!", "Успешно!");
            RefreshDataGrid(dataGridViewperust);
            
            return;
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
                var addQuery = $"insert into [Телекоммуникационое оборудование] (Наименование,Количество_штук,Инвентарный_номер,Cерийный_номер,Поставщик,Стоимость) values ('{namewalkie}','{kol_vo}','{invnumber}','{sernumber}','{postavka}','{prices}')";
                var command = new SqlCommand(addQuery, database.GetConnection());
                command.ExecuteNonQuery();

                MessageBox.Show("Запись создана", "Успех!");

                database.closeConnection();

                RefreshDataGrid(dataGridViewperust);
                dataGridViewperust.ClearSelection();
            }
        }

        private void panel1_Click(object sender, EventArgs e)
        {
            dataGridViewperust.ClearSelection();
        }
    }
}
