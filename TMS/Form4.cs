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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Product product = new Product();    
            product.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form5 form5 = new Form5();
            form5.Show();
            this.Close();
        }
        private void Form4_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Dispose();
        }

        private void Form4_FormClosed_1(object sender, FormClosedEventArgs e)
        {
            this.Dispose();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void addProductToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void viewCustomerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form7 form7 = new Form7();
            form7.Show();
            this.Hide();
        }

        private void addCustomerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form6 form6 = new Form6();
            form6.Show();
            this.Hide();
        }

        private void updateCustomerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UpdateCustomer updateCustomer = new UpdateCustomer();
            updateCustomer.Show();
            this.Hide();
        }

        private void deleteCustomerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            deletecustomer deletecustomer = new deletecustomer();
            deletecustomer.Show();
            this.Hide();

        }

        private void addProductToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            AddProd addProd = new AddProd();
            addProd.Show();
            this.Hide();
        }

        private void updateProductToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UpdateProduct updateProduct = new UpdateProduct();
            updateProduct.Show();
            this.Hide();
        }

        private void deleteProductToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DeletePro deletePro = new DeletePro();
            deletePro.Show();
            this.Hide();
        }

        private void addClothDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Clothdetails clothdetails = new Clothdetails();
            clothdetails.Show();
            this.Hide();
        }

        private void addProductDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Productdetails productdetails = new Productdetails();
            productdetails.Show();
            this.Hide();
        }

        private void updateClothDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Updateclothdet updateclothdet = new Updateclothdet();
            updateclothdet.Show();
            this.Hide();
        }

        private void updateProductDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UpdateProductdetails productdetails = new UpdateProductdetails();
            productdetails.Show();
            this.Hide();
        }

        private void customerToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form5 form5 = new Form5();
            form5.Show();
            this.Hide();
        }

        private void productToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Product product = new Product();
            product.Show();
            this.Hide();
        }

        private void customerToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
