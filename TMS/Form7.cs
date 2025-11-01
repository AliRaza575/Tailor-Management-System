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
    public partial class Form7 : Form
    {
       
        public Form7()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string C_id = textBox1.Text;
            BL bL = new BL();
            bL.checkviewcust(C_id);
            DataTable dt = new DataTable();
            DL dl = new DL();
            dt = dl.viewcustomer(C_id);
            dataGridView1.DataSource = dt;
        }

        private void Form7_Load(object sender, EventArgs e)
        {
           
        }
        public void loaddataingrid(DataTable dt)
        {
            
        }

        private void mainMenuToolStripMenuItem_Click(object sender, EventArgs e)
        {
          
        }

        private void customerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form5 form = new Form5();
            form.Show();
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
            Form6 form5 = new Form6();
            form5.Show();
            this.Close();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            deletecustomer deletePro = new deletecustomer();
            deletePro.Show();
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

        private void updateToolStripMenuItem1_Click(object sender, EventArgs e)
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

        private void Form7_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Dispose();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form5 form5 = new Form5();
            form5.Show();
            this.Close();
        }
    }
}
