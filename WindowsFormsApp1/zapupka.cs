using autic;
using Excel = Microsoft.Office.Interop.Excel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace WindowsFormsApp1
{
    
    public partial class zapupka : MetroFramework.Forms.MetroForm
    {
        private wordExporter wordExporter;
        BASE database = new BASE();
        public zapupka()
        {
            InitializeComponent();
        }

        private void zapupka_Load(object sender, EventArgs e)
        {
            wordExporter = new wordExporter();
            сreatecolum();
            RefreshDataGrid(dataGridView1);
            dataGridView1.ClearSelection();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            database.openConnection();



            var namewalkie = name.Text;
            if (string.IsNullOrEmpty(namewalkie))
            {

                MessageBox.Show("Введите Наименование", "Ошибка!");
                return;

            }
            var mdl = model.Text;
            if (string.IsNullOrEmpty(mdl))
            {

                MessageBox.Show("Введите модель", "Ошибка!");
                return;

            }
            var kol = kolvo.Text;
            if (string.IsNullOrEmpty(kol))
            {

                MessageBox.Show("Введите количество", "Ошибка!");
                return;


            }
            var otdl = otdel.Text;
            if (string.IsNullOrEmpty(otdl))
            {

                MessageBox.Show("Введите отдел куда нужно закупить оборудование", "Ошибка!");
                return;

            }

            else
            {
                var addQuery = $"insert into Закупка (Наименование,Модель,Количество,Отдел) values ('{namewalkie}','{mdl}','{kol}','{otdl}')";
                var command = new SqlCommand(addQuery, database.GetConnection());
                command.ExecuteNonQuery();

                MessageBox.Show("Запись создана", "Успех!");

                database.closeConnection();

                RefreshDataGrid(dataGridView1);
                dataGridView1.ClearSelection();

            }
        }
        private void сreatecolum()
        {
            dataGridView1.Columns.Add("ID", "ID");
            this.dataGridView1.Columns["ID"].Visible = false;
            dataGridView1.Columns.Add("Наименование", "Наименование");
            dataGridView1.Columns.Add("Модель", "Модель оборудования");
            dataGridView1.Columns.Add("Количество", "Количество");
            dataGridView1.Columns.Add("Отдел", "Отдел куда закупается оборудование");
            

        }
        private void ReadSingleRow(DataGridView dgw, IDataRecord record)
        {
            dgw.Rows.Add(record.GetInt32(0), record.GetString(1), record.GetString(2), record.GetString(3), record.GetString(4));
        }
        private void RefreshDataGrid(DataGridView dgw)
        {
            dgw.Rows.Clear();

            string queryString = $"select ID,Наименование,Модель,Количество,Отдел from Закупка";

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

            if (dataGridView1.SelectedCells.Count > 0)
            {
                int selectedrowindex = dataGridView1.SelectedCells[0].RowIndex;
                DataGridViewRow selectedRow = dataGridView1.Rows[selectedrowindex];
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


            string querystring = $"delete from Закупка where ID = '{CellId()}'";
            SqlCommand command = new SqlCommand(querystring, database.GetConnection());
            database.openConnection();
            command.ExecuteNonQuery();

            RefreshDataGrid(dataGridView1);
            dataGridView1.ClearSelection();
            return;
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Excel.Application exApp = new Excel.Application();

            exApp.Workbooks.Add();
            Excel.Worksheet wsh = (Excel.Worksheet)exApp.ActiveSheet;
            int i, j;
            for (i = 0; i <= dataGridView1.RowCount - 2; i++)
            {
                for (j = 0; j <= dataGridView1.ColumnCount - 1; j++)
                {
                    wsh.Cells[i + 1, j + 1] = dataGridView1[j, i].Value.ToString();
                }
            }
            exApp.Visible = true;
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            wordExporter.WordExport(dataGridView1);
        }
    }
}
