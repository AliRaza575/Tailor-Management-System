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
    public partial class UpdateProduct : Form
    {
        public UpdateProduct()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            UpdateProductdetails updateProductdetails = new UpdateProductdetails();
            updateProductdetails.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Product product = new Product();
            product.Show();
            this.Close();
        }

        private void UpdateProduct_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Updateclothdet updateclothdet = new Updateclothdet();
            updateclothdet.Show();
            this.Close();
        }

        private void mainMenuToolStripMenuItem_Click(object sender, EventArgs e)
        {
 
        }

        private void customerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form5 form5= new Form5();
            form5.Show();
            this.Close();
        }

        private void productToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Product product= new Product();
            product.Show();
            this.Close();
        }

        private void addToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form6 form6= new Form6();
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
            Form7 form7= new Form7();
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
            UpdateCustomer updateCustomer1=new UpdateCustomer();
            updateCustomer1.Show();
            this.Close();
        }

        private void viewToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            viewprod viewprod1=new viewprod();
            viewprod1.Show();
            this.Close();
        }

        private void UpdateProduct_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Dispose();
        }
    }
}
