using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.Expando;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TMS
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }
        bool expand=false;
        bool expand1 = false;

        public void loadform(object form)
        {
            if(this.mainpanel.Controls.Count > 0)
            {
                this.mainpanel.Controls.RemoveAt(0);
            }
            Form f = form as Form;
            f.TopLevel = false;
            f.Dock=DockStyle.Fill;
            this.mainpanel.Controls.Add(f);
            this.mainpanel.Tag = f;
            f.Show();
        }
        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Add_Click(object sender, EventArgs e)
        {
            loadform(new Form6());
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            loadform(new deletecustomer());
        }

        private void CustomerTransition_Tick(object sender, EventArgs e)
        {
            if (expand == true)
            {
                CustomerContainer.Height += 10;
                if (CustomerContainer.Height >= 255)
                {
                    CustomerTransition.Stop();
                    expand = false;
                }

            }
            else
            {
                CustomerContainer.Height -= 10;
                if (CustomerContainer.Height <= 38)
                {
                    CustomerTransition.Stop();
                    expand = true;
                }
            }
        }

        private void Customer_Click(object sender, EventArgs e)
        {
            CustomerTransition.Start();
        }

        private void ProductTransition_Tick(object sender, EventArgs e)
        {
            if (expand1 == true)
            {
                ProductContainer.Height += 10;
                if (ProductContainer.Height >= 255)
                {
                    ProductTransition.Stop();
                    expand1 = false;
                }

            }
            else
            {
                ProductContainer.Height -= 10;
                if (ProductContainer.Height <= 38)
                {
                    ProductTransition.Stop();
                    expand1 = true;
                }
            }
        }

        private void product_Click(object sender, EventArgs e)
        {
            ProductTransition.Start();
        }

        private void CustomerContainer_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Addprod_Click(object sender, EventArgs e)
        {
            loadform(new Clothdetails());
        }

        private void updateprod_Click(object sender, EventArgs e)
        {
            loadform(new Productdetails());
        }

        private void deleteprod_Click(object sender, EventArgs e)
        {
            loadform(new Updateclothdet());
        }

        private void viewprod_Click(object sender, EventArgs e)
        {
            loadform(new UpdateProductdetails());
        }

        private void mainpanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void View_Click(object sender, EventArgs e)
        {
            loadform(new Form7());
        }

        private void Update_Click(object sender, EventArgs e)
        {
            loadform(new UpdateCustomer ());
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            loadform(new viewproddetails());
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            loadform(new DeletePro());
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            loadform(new viewclothdet());
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void Main_Load(object sender, EventArgs e)
        {

        }

        private void Main_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Dispose();
        }
    }
}
