using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TMS
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string username = textBox2.Text;
            string password= textBox3.Text;
            Business_Logic.BL hah = new Business_Logic.BL();
            hah.SignUp(username, password);

            textBox2.Text="";
            textBox3.Text = "";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            
           
            
            Form1 form = new Form1();
            form.Show();
            this.Close();

        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Form3_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Dispose();
        }
    }
}
;
