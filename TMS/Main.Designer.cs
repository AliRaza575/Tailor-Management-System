namespace TMS
{
    partial class Main
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.CustomerContainer = new System.Windows.Forms.FlowLayoutPanel();
            this.Customer = new Guna.UI2.WinForms.Guna2Button();
            this.Add = new Guna.UI2.WinForms.Guna2Button();
            this.Update = new Guna.UI2.WinForms.Guna2Button();
            this.Delete = new Guna.UI2.WinForms.Guna2Button();
            this.View = new Guna.UI2.WinForms.Guna2Button();
            this.ProductContainer = new System.Windows.Forms.FlowLayoutPanel();
            this.product = new Guna.UI2.WinForms.Guna2Button();
            this.Addprod = new Guna.UI2.WinForms.Guna2Button();
            this.updateprod = new Guna.UI2.WinForms.Guna2Button();
            this.viewprod = new Guna.UI2.WinForms.Guna2Button();
            this.deleteprod = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button4 = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button2 = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button3 = new Guna.UI2.WinForms.Guna2Button();
            this.CustomerTransition = new System.Windows.Forms.Timer(this.components);
            this.ProductTransition = new System.Windows.Forms.Timer(this.components);
            this.panel2 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.mainpanel = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.CustomerContainer.SuspendLayout();
            this.ProductContainer.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Controls.Add(this.pictureBox2);
            this.panel1.Controls.Add(this.CustomerContainer);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(200, 823);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::TMS.Properties.Resources.pngegg__20_1;
            this.pictureBox2.Location = new System.Drawing.Point(3, 12);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(184, 157);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 0;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // CustomerContainer
            // 
            this.CustomerContainer.Controls.Add(this.Customer);
            this.CustomerContainer.Controls.Add(this.Add);
            this.CustomerContainer.Controls.Add(this.Update);
            this.CustomerContainer.Controls.Add(this.Delete);
            this.CustomerContainer.Controls.Add(this.View);
            this.CustomerContainer.Location = new System.Drawing.Point(0, 185);
            this.CustomerContainer.Name = "CustomerContainer";
            this.CustomerContainer.Size = new System.Drawing.Size(194, 274);
            this.CustomerContainer.TabIndex = 1;
            this.CustomerContainer.Paint += new System.Windows.Forms.PaintEventHandler(this.CustomerContainer_Paint);
            // 
            // Customer
            // 
            this.Customer.Animated = true;
            this.Customer.AutoRoundedCorners = true;
            this.Customer.BackColor = System.Drawing.Color.Transparent;
            this.Customer.BorderRadius = 21;
            this.Customer.BorderStyle = System.Drawing.Drawing2D.DashStyle.DashDot;
            this.Customer.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.Customer.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.Customer.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.Customer.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.Customer.FillColor = System.Drawing.Color.Transparent;
            this.Customer.Font = new System.Drawing.Font("Tahoma", 11F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Customer.ForeColor = System.Drawing.Color.RosyBrown;
            this.Customer.IndicateFocus = true;
            this.Customer.Location = new System.Drawing.Point(3, 3);
            this.Customer.Name = "Customer";
            this.Customer.Size = new System.Drawing.Size(177, 45);
            this.Customer.TabIndex = 0;
            this.Customer.Text = "Customer";
            this.Customer.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.Customer.UseTransparentBackground = true;
            this.Customer.Click += new System.EventHandler(this.Customer_Click);
            // 
            // Add
            // 
            this.Add.Animated = true;
            this.Add.AutoRoundedCorners = true;
            this.Add.BackColor = System.Drawing.Color.Transparent;
            this.Add.BorderRadius = 21;
            this.Add.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.Add.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.Add.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.Add.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.Add.FillColor = System.Drawing.Color.Transparent;
            this.Add.Font = new System.Drawing.Font("Tahoma", 11F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Add.ForeColor = System.Drawing.Color.RosyBrown;
            this.Add.IndicateFocus = true;
            this.Add.Location = new System.Drawing.Point(3, 54);
            this.Add.Name = "Add";
            this.Add.Size = new System.Drawing.Size(135, 44);
            this.Add.TabIndex = 0;
            this.Add.Text = "Add";
            this.Add.UseTransparentBackground = true;
            this.Add.Click += new System.EventHandler(this.Add_Click);
            // 
            // Update
            // 
            this.Update.Animated = true;
            this.Update.AutoRoundedCorners = true;
            this.Update.BackColor = System.Drawing.Color.Transparent;
            this.Update.BorderRadius = 21;
            this.Update.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.Update.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.Update.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.Update.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.Update.FillColor = System.Drawing.Color.Transparent;
            this.Update.Font = new System.Drawing.Font("Tahoma", 11F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Update.ForeColor = System.Drawing.Color.RosyBrown;
            this.Update.IndicateFocus = true;
            this.Update.Location = new System.Drawing.Point(3, 104);
            this.Update.Name = "Update";
            this.Update.Size = new System.Drawing.Size(135, 44);
            this.Update.TabIndex = 0;
            this.Update.Text = "Update";
            this.Update.UseTransparentBackground = true;
            this.Update.Click += new System.EventHandler(this.Update_Click);
            // 
            // Delete
            // 
            this.Delete.AutoRoundedCorners = true;
            this.Delete.BorderRadius = 21;
            this.Delete.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.Delete.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.Delete.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.Delete.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.Delete.FillColor = System.Drawing.Color.Transparent;
            this.Delete.Font = new System.Drawing.Font("Tahoma", 11F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Delete.ForeColor = System.Drawing.Color.RosyBrown;
            this.Delete.Location = new System.Drawing.Point(3, 154);
            this.Delete.Name = "Delete";
            this.Delete.Size = new System.Drawing.Size(135, 44);
            this.Delete.TabIndex = 0;
            this.Delete.Text = "Delete";
            this.Delete.Click += new System.EventHandler(this.Delete_Click);
            // 
            // View
            // 
            this.View.AutoRoundedCorners = true;
            this.View.BorderRadius = 21;
            this.View.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.View.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.View.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.View.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.View.FillColor = System.Drawing.Color.Transparent;
            this.View.Font = new System.Drawing.Font("Tahoma", 11F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.View.ForeColor = System.Drawing.Color.RosyBrown;
            this.View.Location = new System.Drawing.Point(3, 204);
            this.View.Name = "View";
            this.View.Size = new System.Drawing.Size(135, 44);
            this.View.TabIndex = 0;
            this.View.Text = "View";
            this.View.Click += new System.EventHandler(this.View_Click);
            // 
            // ProductContainer
            // 
            this.ProductContainer.BackColor = System.Drawing.Color.Transparent;
            this.ProductContainer.Controls.Add(this.product);
            this.ProductContainer.Controls.Add(this.Addprod);
            this.ProductContainer.Controls.Add(this.updateprod);
            this.ProductContainer.Controls.Add(this.viewprod);
            this.ProductContainer.Controls.Add(this.deleteprod);
            this.ProductContainer.Controls.Add(this.guna2Button4);
            this.ProductContainer.Controls.Add(this.guna2Button2);
            this.ProductContainer.Controls.Add(this.guna2Button3);
            this.ProductContainer.Location = new System.Drawing.Point(3, 172);
            this.ProductContainer.Name = "ProductContainer";
            this.ProductContainer.Size = new System.Drawing.Size(265, 427);
            this.ProductContainer.TabIndex = 1;
            // 
            // product
            // 
            this.product.Animated = true;
            this.product.AutoRoundedCorners = true;
            this.product.BackColor = System.Drawing.Color.Transparent;
            this.product.BorderRadius = 21;
            this.product.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.product.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.product.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.product.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.product.FillColor = System.Drawing.Color.Transparent;
            this.product.Font = new System.Drawing.Font("Tahoma", 11F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.product.ForeColor = System.Drawing.Color.RosyBrown;
            this.product.IndicateFocus = true;
            this.product.Location = new System.Drawing.Point(3, 3);
            this.product.Name = "product";
            this.product.Size = new System.Drawing.Size(187, 45);
            this.product.TabIndex = 0;
            this.product.Text = "Product";
            this.product.UseTransparentBackground = true;
            this.product.Click += new System.EventHandler(this.product_Click);
            // 
            // Addprod
            // 
            this.Addprod.AutoRoundedCorners = true;
            this.Addprod.BorderRadius = 21;
            this.Addprod.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.Addprod.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.Addprod.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.Addprod.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.Addprod.FillColor = System.Drawing.Color.Transparent;
            this.Addprod.Font = new System.Drawing.Font("Tahoma", 11F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Addprod.ForeColor = System.Drawing.Color.RosyBrown;
            this.Addprod.Location = new System.Drawing.Point(3, 54);
            this.Addprod.Name = "Addprod";
            this.Addprod.Size = new System.Drawing.Size(146, 45);
            this.Addprod.TabIndex = 0;
            this.Addprod.Text = "Add Cloth";
            this.Addprod.Click += new System.EventHandler(this.Addprod_Click);
            // 
            // updateprod
            // 
            this.updateprod.Animated = true;
            this.updateprod.AutoRoundedCorners = true;
            this.updateprod.BackColor = System.Drawing.Color.Transparent;
            this.updateprod.BorderRadius = 21;
            this.updateprod.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.updateprod.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.updateprod.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.updateprod.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.updateprod.FillColor = System.Drawing.Color.Transparent;
            this.updateprod.Font = new System.Drawing.Font("Tahoma", 11F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.updateprod.ForeColor = System.Drawing.Color.RosyBrown;
            this.updateprod.IndicateFocus = true;
            this.updateprod.Location = new System.Drawing.Point(3, 105);
            this.updateprod.Name = "updateprod";
            this.updateprod.Size = new System.Drawing.Size(205, 45);
            this.updateprod.TabIndex = 0;
            this.updateprod.Text = "Add product";
            this.updateprod.UseTransparentBackground = true;
            this.updateprod.Click += new System.EventHandler(this.updateprod_Click);
            // 
            // viewprod
            // 
            this.viewprod.AutoRoundedCorners = true;
            this.viewprod.BorderRadius = 21;
            this.viewprod.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.viewprod.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.viewprod.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.viewprod.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.viewprod.FillColor = System.Drawing.Color.Transparent;
            this.viewprod.Font = new System.Drawing.Font("Tahoma", 11F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.viewprod.ForeColor = System.Drawing.Color.RosyBrown;
            this.viewprod.Location = new System.Drawing.Point(3, 156);
            this.viewprod.Name = "viewprod";
            this.viewprod.Size = new System.Drawing.Size(217, 45);
            this.viewprod.TabIndex = 0;
            this.viewprod.Text = "Update Product";
            this.viewprod.Click += new System.EventHandler(this.viewprod_Click);
            // 
            // deleteprod
            // 
            this.deleteprod.AutoRoundedCorners = true;
            this.deleteprod.BorderRadius = 21;
            this.deleteprod.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.deleteprod.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.deleteprod.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.deleteprod.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.deleteprod.FillColor = System.Drawing.Color.Transparent;
            this.deleteprod.Font = new System.Drawing.Font("Tahoma", 11F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deleteprod.ForeColor = System.Drawing.Color.RosyBrown;
            this.deleteprod.Location = new System.Drawing.Point(3, 207);
            this.deleteprod.Name = "deleteprod";
            this.deleteprod.Size = new System.Drawing.Size(205, 45);
            this.deleteprod.TabIndex = 0;
            this.deleteprod.Text = "Update Cloth";
            this.deleteprod.Click += new System.EventHandler(this.deleteprod_Click);
            // 
            // guna2Button4
            // 
            this.guna2Button4.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button4.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button4.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button4.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button4.FillColor = System.Drawing.Color.Transparent;
            this.guna2Button4.Font = new System.Drawing.Font("Tahoma", 11F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2Button4.ForeColor = System.Drawing.Color.RosyBrown;
            this.guna2Button4.Location = new System.Drawing.Point(3, 258);
            this.guna2Button4.Name = "guna2Button4";
            this.guna2Button4.Size = new System.Drawing.Size(180, 45);
            this.guna2Button4.TabIndex = 0;
            this.guna2Button4.Text = "View Cloth";
            this.guna2Button4.Click += new System.EventHandler(this.guna2Button4_Click);
            // 
            // guna2Button2
            // 
            this.guna2Button2.Animated = true;
            this.guna2Button2.AutoRoundedCorners = true;
            this.guna2Button2.BackColor = System.Drawing.Color.Transparent;
            this.guna2Button2.BorderRadius = 21;
            this.guna2Button2.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button2.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button2.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button2.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button2.FillColor = System.Drawing.Color.Transparent;
            this.guna2Button2.Font = new System.Drawing.Font("Tahoma", 11F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2Button2.ForeColor = System.Drawing.Color.RosyBrown;
            this.guna2Button2.IndicateFocus = true;
            this.guna2Button2.Location = new System.Drawing.Point(3, 309);
            this.guna2Button2.Name = "guna2Button2";
            this.guna2Button2.Size = new System.Drawing.Size(214, 45);
            this.guna2Button2.TabIndex = 0;
            this.guna2Button2.Text = "View Product";
            this.guna2Button2.UseTransparentBackground = true;
            this.guna2Button2.Click += new System.EventHandler(this.guna2Button2_Click);
            // 
            // guna2Button3
            // 
            this.guna2Button3.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button3.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button3.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button3.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button3.FillColor = System.Drawing.Color.Transparent;
            this.guna2Button3.Font = new System.Drawing.Font("Segoe UI", 11F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2Button3.ForeColor = System.Drawing.Color.RosyBrown;
            this.guna2Button3.Location = new System.Drawing.Point(3, 360);
            this.guna2Button3.Name = "guna2Button3";
            this.guna2Button3.Size = new System.Drawing.Size(180, 45);
            this.guna2Button3.TabIndex = 1;
            this.guna2Button3.Text = "Delete";
            this.guna2Button3.Click += new System.EventHandler(this.guna2Button3_Click);
            // 
            // CustomerTransition
            // 
            this.CustomerTransition.Interval = 10;
            this.CustomerTransition.Tick += new System.EventHandler(this.CustomerTransition_Tick);
            // 
            // ProductTransition
            // 
            this.ProductTransition.Interval = 10;
            this.ProductTransition.Tick += new System.EventHandler(this.ProductTransition_Tick);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel2.Controls.Add(this.pictureBox1);
            this.panel2.Controls.Add(this.ProductContainer);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel2.Location = new System.Drawing.Point(757, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(220, 823);
            this.panel2.TabIndex = 1;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::TMS.Properties.Resources.pngegg__21_1;
            this.pictureBox1.Location = new System.Drawing.Point(20, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(166, 154);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // mainpanel
            // 
            this.mainpanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainpanel.Location = new System.Drawing.Point(200, 0);
            this.mainpanel.Name = "mainpanel";
            this.mainpanel.Size = new System.Drawing.Size(557, 823);
            this.mainpanel.TabIndex = 2;
            this.mainpanel.Paint += new System.Windows.Forms.PaintEventHandler(this.mainpanel_Paint);
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(977, 823);
            this.Controls.Add(this.mainpanel);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Name = "Main";
            this.Text = "Main";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Main_FormClosed);
            this.Load += new System.EventHandler(this.Main_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.CustomerContainer.ResumeLayout(false);
            this.ProductContainer.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private Guna.UI2.WinForms.Guna2Button Add;
        private Guna.UI2.WinForms.Guna2Button Customer;
        private Guna.UI2.WinForms.Guna2Button View;
        private Guna.UI2.WinForms.Guna2Button Update;
        private Guna.UI2.WinForms.Guna2Button Delete;
        private System.Windows.Forms.FlowLayoutPanel CustomerContainer;
        private System.Windows.Forms.Timer CustomerTransition;
        private System.Windows.Forms.Timer ProductTransition;
        private System.Windows.Forms.FlowLayoutPanel ProductContainer;
        private Guna.UI2.WinForms.Guna2Button product;
        private Guna.UI2.WinForms.Guna2Button Addprod;
        private Guna.UI2.WinForms.Guna2Button updateprod;
        private Guna.UI2.WinForms.Guna2Button deleteprod;
        private Guna.UI2.WinForms.Guna2Button viewprod;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel mainpanel;
        private Guna.UI2.WinForms.Guna2Button guna2Button2;
        private Guna.UI2.WinForms.Guna2Button guna2Button3;
        private Guna.UI2.WinForms.Guna2Button guna2Button4;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}