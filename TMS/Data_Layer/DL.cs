using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace TMS.Data_Layer
{
    internal class DL
    {
        string connection = "Data Source=MIRZA;Initial Catalog=TMS;Integrated Security=True;";

        public void Signup(string username, string password)
        {
            SqlConnection con = new SqlConnection(connection);
            con.Open();
            SqlCommand comtocheck = new SqlCommand("Select username from Logintable where username='" + username + "'", con);
            SqlDataAdapter sqd = new SqlDataAdapter(comtocheck);
            DataTable dt = new DataTable();
            sqd.Fill(dt);
            if (dt.Rows.Count > 0)
            {

                MessageBox.Show("Already Exist!");
            }
            else
            {
                string query = "Insert into Logintable (username,password) VALUES('" + username + "','" + password + "')";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Successfully Signed Up");
            }
            con.Close();

        }
        public void signIn(string username, string password)
        {
            bool check=false;
            SqlConnection con = new SqlConnection(connection);
            con.Open();
            string query = "Select * from Logintable";
            SqlCommand cmd = new SqlCommand(query, con);
            var abc=cmd.ExecuteReader();
            while(abc.Read())
            {
                string storedUN = abc["Username"].ToString();
                string storedPW = abc["Password"].ToString();
                if(storedUN == username &&  storedPW == password )
                {
                    check = true;
                    MessageBox.Show("User has been successfully signed in");
                    Main form4 = new Main();
                    form4.Show();
                    Form2 form2 = new Form2();
                    form2.Close();
                    break;
                    
                }
            }
            if (!check)
            {
                MessageBox.Show("Sign In Failed"); 
                Form2 f=new Form2();
                f.Show();

            }
            con.Close();
        }
        public void AddCustomer(string C_Id, string C_name,string Cont_Info,string Address)
        {
            SqlConnection con = new SqlConnection(connection);
            con.Open();
            SqlCommand comtocheck = new SqlCommand("Select CustomerID from Customer where CustomerID='" + int.Parse(C_Id) + "'", con);
            SqlDataAdapter sqd=new SqlDataAdapter(comtocheck);
            DataTable dt=new DataTable();
            sqd.Fill(dt);
            if (dt.Rows.Count > 0)
            {
               
                MessageBox.Show("Already Exist!");
            }
            else
            {
                string query = "Insert into Customer (CustomerID,Customername,ContactInfo,Address) VALUES('" + C_Id + "','" + C_name + "','" + Cont_Info + "','" + Address + "' )";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Successfully Added!");
            }
            con.Close();

        }
        public DataTable viewcustomer(string C_Id)
        {
            SqlConnection conn=new SqlConnection(connection);
            conn.Open();
            string query="Select * from Customer Where CustomerID=('"+ C_Id + "' )";
            SqlDataAdapter sqlda=new SqlDataAdapter(query, conn);
            DataTable dt=new DataTable();
            sqlda.Fill(dt);
            return dt;
            conn.Close();         
        }
        public void deleteCustomer(string C_Id)
        {
            SqlConnection con = new SqlConnection(connection);
            con.Open();
            SqlCommand comtocheck = new SqlCommand("Select CustomerID from Customer where CustomerID='" + int.Parse(C_Id) + "'", con);
            SqlDataAdapter sqd = new SqlDataAdapter(comtocheck);
            DataTable dt = new DataTable();
            sqd.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                if (MessageBox.Show("Are you sure to delete?", "delete record", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    string query = "Delete from Customer Where CustomerID=('" + int.Parse(C_Id) + "')";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Delete Successfully!");
                }
            }
            else
            {
                MessageBox.Show("Id not found");
            }
            con.Close();

        }
        public void UpdateCustomer(string C_Id, string C_name, string Cont_info, string Address)
        {
            SqlConnection con = new SqlConnection(connection);
            con.Open();
            SqlCommand comtocheck = new SqlCommand("Select CustomerID from Customer where CustomerID='" + int.Parse(C_Id) + "'", con);
            SqlDataAdapter sqd = new SqlDataAdapter(comtocheck);
            DataTable dt = new DataTable();
            sqd.Fill(dt);
            if (dt.Rows.Count > 0)
            {

                string query = "UPDATE Customer SET Customername = @C_name, Contactinfo = @Cont_info, Address = @Address WHERE CustomerID = @C_Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@C_name", C_name);
                cmd.Parameters.AddWithValue("@Cont_info", Cont_info);
                cmd.Parameters.AddWithValue("@Address", Address);
                cmd.Parameters.AddWithValue("@C_Id", int.Parse(C_Id)); // Assuming CustomerID is an integer
                cmd.ExecuteNonQuery();
                MessageBox.Show("Updated successfully!");
            }
            else
            {
                MessageBox.Show("Id not found");
               
            }
            con.Close();

        }
        public void Addclothdetails(string P_Id,string AR,string CW,string QL,string SL)
        {
            SqlConnection con = new SqlConnection(connection);
            con.Open();
            SqlCommand comtocheck = new SqlCommand("Select ProductID from Cloth_Details where ProductID='" + int.Parse(P_Id) + "'", con);
            SqlDataAdapter sqd = new SqlDataAdapter(comtocheck);
            DataTable dt = new DataTable();
            sqd.Fill(dt);
            if (dt.Rows.Count > 0)
            {

                MessageBox.Show("Already Exist!");
            }
            else
            {
                string query = "Insert into Cloth_Details (ProductID,ArmLength,ChestWidth,QameezLength,SalwarLength) VALUES('" + P_Id + "','"  + AR + "','" + CW + "','" + QL + "','" + SL +  "' )";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Successfully Added!");
            }
            con.Close();

        }
        public void AddProductdetails(string P_Id, string C_id, string N, string P, string S,string T,string Date)
        {
            SqlConnection con = new SqlConnection(connection);
            con.Open();
            SqlCommand comtocheck = new SqlCommand("Select CustomerID from Customer where CustomerID='" + int.Parse(C_id) + "'", con);
            SqlDataAdapter sqd = new SqlDataAdapter(comtocheck);
            DataTable dt = new DataTable();
            sqd.Fill(dt);
            if (dt.Rows.Count > 0)
            {

                SqlCommand comtocheck1 = new SqlCommand("Select ProductID from Product_Details where ProductID='" + int.Parse(P_Id) + "'", con);
                SqlDataAdapter sqd1 = new SqlDataAdapter(comtocheck1);
                DataTable dt1 = new DataTable();
                sqd1.Fill(dt1);
                if (dt1.Rows.Count > 0)
                {

                    MessageBox.Show("Already Exist!");
                }
                else
                {
                    string query = "Insert into Product_Details (ProductID,CustomerID,Name,Payement,status,Type,Date) VALUES('" + P_Id + "','" + C_id + "','" + N + "','" + P + "','" + S + "','" + T + "','" + Date + "' )";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Successfully Added!");
                }
            }
            else
            {
                MessageBox.Show("Id is not Found in Customer Table!");
            }
            con.Close();

        }
        public void UpdateProdductdetails(string P_Id, string C_Id, string Name, string P,string S,string T)
        {
            SqlConnection con = new SqlConnection(connection);
            con.Open();
            SqlCommand comtocheck1 = new SqlCommand("Select ProductID from Cloth_Details where ProductID='" + int.Parse(P_Id) + "'", con);
            SqlDataAdapter sqd1 = new SqlDataAdapter(comtocheck1);
            DataTable dt1 = new DataTable();
            sqd1.Fill(dt1);
            if (dt1.Rows.Count > 0)
            {
                
                SqlCommand comtocheck = new SqlCommand("Select ProductID from Product_Details where ProductID='" + int.Parse(P_Id) + "'", con);
                SqlDataAdapter sqd = new SqlDataAdapter(comtocheck);
                DataTable dt = new DataTable();
                sqd.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    string query = "UPDATE Product_Details SET CustomerID = @C_Id, Name = @P_Name, Payement = @Payement ,status=@status, Type=@Type WHERE  ProductID= @P_Id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@C_Id", int.Parse(C_Id));
                    cmd.Parameters.AddWithValue("@P_Name", Name);
                    cmd.Parameters.AddWithValue("@Payement", P);
                    cmd.Parameters.AddWithValue("@status", S);
                    cmd.Parameters.AddWithValue("@Type", T);
                    cmd.Parameters.AddWithValue("@P_Id", P_Id);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Updated successfully!");
                }
                else
                {
                    MessageBox.Show("Id not found!");
                }
            }
            else
            {
                MessageBox.Show("Id is not found in Clothdetails");
            }
            con.Close();

        }
        public void UpdateClothdetails(string P_Id, string AR, string CW, string QL, string SL)
        {
            SqlConnection con = new SqlConnection(connection);
            con.Open();
            SqlCommand comtocheck = new SqlCommand("Select ProductID from Product_Details where ProductID='" + int.Parse(P_Id) + "'", con);
            SqlDataAdapter sqd = new SqlDataAdapter(comtocheck);
            DataTable dt = new DataTable();
            sqd.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                SqlCommand comtocheck1 = new SqlCommand("Select ProductID from Cloth_Details where ProductID='" + int.Parse(P_Id) + "'", con);
                SqlDataAdapter sqd1 = new SqlDataAdapter(comtocheck1);
                DataTable dt1 = new DataTable();
                sqd1.Fill(dt1);
                if (dt1.Rows.Count > 0)
                {
                    string query = "UPDATE Cloth_Details SET ArmLength = @ArmLength, ChestWidth = @ChestWidth, QameezLength = @QameezLength ,SalwarLength=@SalwarLength WHERE  ProductID= @P_Id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@ArmLength", AR);
                    cmd.Parameters.AddWithValue("@ChestWidth", CW);
                    cmd.Parameters.AddWithValue("@QameezLength", QL);
                    cmd.Parameters.AddWithValue("@SalwarLength", SL);
                    cmd.Parameters.AddWithValue("@P_Id", P_Id);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Updated successfully!");
                }

                else
                {
                    MessageBox.Show("Id not Found!");
                }
            }
            else
            {
                MessageBox.Show("Id is not found in ProductDetails!");
            }
            con.Close();

        }
        public void deleteProd(string P_Id)
        {
            SqlConnection con = new SqlConnection(connection);
            con.Open();
            SqlCommand comtocheck = new SqlCommand("Select ProductID from Cloth_Details where ProductID='" + int.Parse(P_Id) + "'", con);
            SqlDataAdapter sqd = new SqlDataAdapter(comtocheck);
            DataTable dt = new DataTable();
            sqd.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                if (MessageBox.Show("Are you sure to delete?", "delete record", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    string query = "Delete from Product_Details Where ProductID=('" + int.Parse(P_Id) + "')";
                    string query1 = "Delete from Cloth_Details Where ProductID=('" + int.Parse(P_Id) + "')";
                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlCommand cmd1 = new SqlCommand(query1, con);
                    cmd.ExecuteNonQuery();
                    cmd1.ExecuteNonQuery();
                    MessageBox.Show("Delete Successfully!");

                }
            }
            else
            {
                MessageBox.Show("Id not Found!");
            }
            con.Close();

        }
        public DataTable viewproddet(string P_id)
        {
            SqlConnection sqlConnection = new SqlConnection(connection);
            sqlConnection.Open();
            string query = "Select * from Product_Details where ProductID= ('" + P_id +"')";
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(query,sqlConnection);
            DataTable dt = new DataTable();
            sqlDataAdapter.Fill(dt);
            return dt;
            sqlConnection.Close();
        }
        public DataTable viewclothdet(string P_Id)
        {
            SqlConnection con=new SqlConnection(connection);
            con.Open();
            string query = "Select * from Cloth_Details where ProductID= ('" + P_Id + "')";
            SqlDataAdapter sqlDataAdapter= new SqlDataAdapter(query,con);
            DataTable dt = new DataTable();
            sqlDataAdapter.Fill(dt);
            return dt;
            con.Close() ;
        }
    }
}
