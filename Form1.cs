using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PR_11_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Student stud = new Student((double)numericUpDown1.Value);

            stud.name = textBox1.Text;
            stud.rost = (double)numericUpDown1.Value;
            stud.Student2((double)numericUpDown2.Value);
            stud.eda = (double)numericUpDown3.Value;
            stud.SetEat(stud.eda);



            MessageBox.Show(string.Format($"\nСтудент c кг еды - {stud.eda}: { stud.name} \nрост: { stud.rost} \nвес: { stud.GetEat()}"));
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDown3_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
