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

namespace TMS
{
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }

        private void Done_Click(object sender, EventArgs e)
        {
            string C_ID=textBox1.Text;
            string C_Name=textBox2.Text;
            string Cont_Info=textBox3.Text;
            string Address=textBox4.Text;
            
            Business_Logic.BL a=new Business_Logic.BL();
            a.checkCustomerData(C_ID, C_Name, Cont_Info, Address);
            
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Dispose();
            GC.Collect();
            this.Hide();
            Form5 form = new Form5();
            form.Show();
        }

        private void Form6_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void mainMenuToolStripMenuItem_Click(object sender, EventArgs e)
        {
          
        }

        private void customerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form5 f=new Form5();
            f.Show();
            this.Close();
        }

        private void productsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Product product = new Product();
            product.Show();
            this.Close();
        }

        private void addToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form6 f=new Form6();
            f.Show(); this.Close();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            deletecustomer deletecustomer=new deletecustomer();
            deletecustomer.Show();
            this.Close();
        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UpdateCustomer updateCustomer=new UpdateCustomer();
            updateCustomer.Show();
            this.Close();
        }

        private void viewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form7 form7 = new Form7();
            form7.Show();
            this.Close();
        }

        private void addToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            AddProd addProd=new AddProd();
            addProd.Show();
            this.Close();
        }

        private void deleteToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            DeletePro deletePro=new DeletePro();
            deletePro.Show();
            this.Close();
        }

        private void updateToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            UpdateProduct updateProduct=new UpdateProduct();
            updateProduct.Show(); this.Close();
        }

        private void viewToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            viewprod viewprod=new viewprod();
            viewprod.Show(); this.Close();
        }

        private void Form6_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Dispose();
        }
    }
}
