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
    public partial class Productdetails : Form
    {
        public Productdetails()
        {
            InitializeComponent();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string P_ID=textBox1.Text;
            string C_ID=textBox2.Text;
            string P_Name=textBox3.Text;
            string P=textBox4.Text;
            string S=textBox5.Text;
            string T=textBox6.Text;
            string Date = dateTimePicker1.Text;

            BL bL = new BL();
            bL.CheckProductdetails(P_ID,C_ID,P_Name,P,S,T,Date);
        }

        private void Productdetails_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddProd addProd = new AddProd();
            addProd.Show();
            this.Close();
        }

        private void mainMenuToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void customerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form5 form5 = new Form5();
            form5.Show();
            this.Close();
        }

        private void productToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Product product = new Product();
            product.Show();
            this.Close();
        }

        private void addToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form6 form6 = new Form6();
            form6.Show();
            this.Close();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            deletecustomer deletecustomer=new deletecustomer();
            deletecustomer.Show();
            this.Close();
        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UpdateCustomer updateCustomer = new UpdateCustomer();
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
            AddProd addProd = new AddProd();
            addProd.Show();
            this.Close();
        }

        private void deleteToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            DeletePro deletePro = new DeletePro();
            deletePro.Show();
            this.Close();
        }

        private void viewToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            UpdateProduct updateProduct = new UpdateProduct();
            updateProduct.Show();
            this.Close();
        }

        private void viewToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            viewprod viewprod = new viewprod();
            viewprod.Show();
            this.Close();
        }

        private void Productdetails_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Dispose();
        }
    }
}
