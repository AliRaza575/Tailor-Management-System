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
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form6 form6 = new Form6();
            form6.Show();
            this.Close();
        }
        private void Form5_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Dispose();
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            deletecustomer deletecustomer = new deletecustomer();
            deletecustomer.Show();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            UpdateCustomer Up=new UpdateCustomer();
            Up.Show();
            this.Close();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            Form7 form7 = new Form7();
            form7.Show();
            this.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();
            form4.Show();
            this.Close();

        }

        private void Form5_Load(object sender, EventArgs e)
        {

        }

        private void mainMenuToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
        }

        private void addProductToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddProd product = new AddProd();
            product.Show();
                this.Close();
        }

        private void addProductDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Productdetails productdetails = new Productdetails();
            productdetails.Show();
            this.Close();
        }

        private void addClothDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Clothdetails clothdetails = new Clothdetails();
            clothdetails.Show();
            this.Close();
        }

        private void deleteProductToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DeletePro deletePro = new DeletePro();
            deletePro.Show();
            this.Close();

        }

        private void updateProductToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UpdateProduct product = new UpdateProduct();
            product.Show();
            this.Close();
        }

        private void updatePorductDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UpdateProductdetails productdetails = new UpdateProductdetails();
            productdetails.Show();
            this.Close();
        }

        private void updateClothDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Updateclothdet updateclothdet = new Updateclothdet();
            updateclothdet.Show();
            this.Close();
        }

        private void viewProductToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void addCustomerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form6 form6 = new Form6();
            form6.Show();
            this.Close();
        }

        private void deleteCustomerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            deletecustomer d = new deletecustomer();
            d.Show();
            this.Close();
        }

        private void updateCustomerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UpdateCustomer updateCustomer = new UpdateCustomer();
            updateCustomer.Show();
            this.Close();
        }

        private void viewCustomerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form7 form7 = new Form7();
            form7.Show();
            this.Close();

        }

        private void cutomerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form5 form5 = new Form5();
            form5.Show();
            this.Close();
        }

        private void productsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Product product = new Product();
            product.Show();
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
            DeletePro deletePro=new DeletePro();
            deletePro.Show();
            this.Close();
        }

        private void updateToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            UpdateProduct product = new UpdateProduct();
            product.Show();
            this.Close();
        }

        private void viewToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            viewprod viewprod=new viewprod();
            viewprod.Show();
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
    }
}
