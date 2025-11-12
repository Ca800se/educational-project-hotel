using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class menu1 : MetroFramework.Forms.MetroForm
    {
        public menu1()
        {
            InitializeComponent();
        }

        private void menu1_Load(object sender, EventArgs e)
        {

        }
        private void addUserControl(UserControl userControl)
        {
            userControl.Dock = DockStyle.Fill;
            panel1.Controls.Clear();
            panel1.Controls.Add(userControl);
            userControl.BringToFront();
        }

 

        private void button2_Click_1(object sender, EventArgs e)
        {
            pecarnia pecarnia = new pecarnia();
            addUserControl(pecarnia);
        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            specoborudovanie specoborudovanie = new specoborudovanie();
            addUserControl(specoborudovanie);
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            perustr perustr = new perustr();
            addUserControl(perustr);
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            zapupka zapupka = new zapupka();
            this.Hide();
            zapupka.ShowDialog();
            this.Show();
        }
    }
}
