using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TMS.Business_Logic;
using TMS.Data_Layer;

namespace TMS
{
    public partial class Form2 : Form
    {
        private DL datalayer;
        public Form2()
        {
            InitializeComponent();
        }
  

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text;
            string password = textBox2.Text;
            BL hah = new BL();
            hah.CheckSignIN(username, password);
            this.Close();
            textBox1.Text="";
            textBox2.Text = "";
        }

        private void button2_Click(object sender, EventArgs e)
        {

            Form1 xyx = new Form1();
            xyx.Show();
            this.Close();
        }
   

        private void Form2_FormClosed_1(object sender, FormClosedEventArgs e)
        {
            this.Dispose();
        }
    }
}
