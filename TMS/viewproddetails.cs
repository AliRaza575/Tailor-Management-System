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
    public partial class viewproddetails : Form
    {
        public viewproddetails()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            string C_id=textBox1.Text;
            BL bL = new BL();
            bL.checkviewprddet(C_id);

            DL dL = new DL();
            dt=dL.viewproddet(C_id);
            dataGridView1.DataSource = dt;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            viewprod viewprod = new viewprod();
            viewprod.Show();
            this.Close();
        }

        private void viewproddetails_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Dispose();
        }

        private void viewproddetails_Load(object sender, EventArgs e)
        {

        }

        private void customerToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form5 form5 = new Form5();
            form5.Show();
            this.Close();
        }

        private void prodductToolStripMenuItem_Click(object sender, EventArgs e)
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
            deletecustomer deletecustomer = new deletecustomer();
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
            AddProd prod = new AddProd();
            prod.Show();
            this.Close();
        }

        private void deleteToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            DeletePro deletePro = new DeletePro();
            deletePro.Show();
            this.Close();
        }

        private void uToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UpdateProduct updateProduct = new UpdateProduct();
            updateProduct.Show();
            this.Close();
        }

        private void viewToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            viewprod viewprod=new viewprod();
            viewprod.Show();
            this.Close();
        }
    }
}
