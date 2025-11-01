using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TMS.Data_Layer;
using System.Data.SqlClient;

namespace TMS.Business_Logic
{
    internal class BL

    {
        public void SignUp(string username, string password)
        {
            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter all the required fields");
            }
            else
            {
                DL obj = new DL();
                obj.Signup(username, password);
            }
        }
        public void CheckSignIN(string username, string password)
        {
            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter all the required fields");
            }
            else
            {
              
                DL obj = new DL();
                obj.signIn(username, password);
            }

        }
        public void checkCustomerData(string C_Id, string C_name, string Cont_Info, string Address)
        {
            if(C_Id =="" || C_name=="" || Cont_Info=="" || Address =="" )
            {
                MessageBox.Show("Please enter all the required fields");
            }
            else
            {
                DL cs=new DL();
                cs.AddCustomer(C_Id, C_name, Cont_Info, Address);
            }
        }
        public void CheckdeleteCustomer(string C_Id)
        {
            if(C_Id=="")
            {
                MessageBox.Show("Please fill all the fields!");
            }
            else
            {
                DL dL=new DL();
                dL.deleteCustomer(C_Id);
            }
        }
        public void checkupdateCus(string C_Id, string C_name, string Cont_Info, string Address)
        {
            if (C_Id == "" || C_name == "" || Cont_Info == "" || Address == "")
            {
                MessageBox.Show("Please enter all the required fields");
            }
            else
            {
                DL cs = new DL();
                cs.UpdateCustomer(C_Id, C_name, Cont_Info, Address);
            }
        }
        public void Checkclothdetails(string P_Id,string AL,string CW,string QL,string SL )
        {
            if(P_Id==""||AL==""||CW==""||QL==""||SL=="")
            {
                MessageBox.Show("Plese Fill all the Fields!");
            }
            else
            { 
                DL dL=new DL();
                dL.Addclothdetails(P_Id,AL,CW, QL, SL);
            }
        }
        public void CheckProductdetails(string P_Id, string C_Id, string N, string P, string S,string T,string Date)
        {
            if (P_Id == "" || C_Id == "" || N == "" || P == "" || S == "" || T==""|| Date=="")
            {
                MessageBox.Show("Plese Fill all the Fields!");
            }
            else
            {
                DL dL = new DL();
                dL.AddProductdetails(P_Id, C_Id, N, P, S,T,Date);
            }
        }
        public void chechUpdteprodDet(string P_Id, string C_Id, string Name, string P, string S, string T)
        {
            if (P_Id == "" || C_Id == "" || Name == "" || P == "" || S == "" || T=="" )
            {
                MessageBox.Show("Plese Fill all the Fields!");

            }
            else
            {
                DL dL = new DL();
                dL.UpdateProdductdetails(P_Id,C_Id, Name, P, S, T);
             
            }
        }
        public void chechUpdteClothdet(string P_Id, string AR, string CW, string QL, string SL)
        {
            if (P_Id == "" || AR == "" || CW == "" || QL == "" || SL == "" )
            {
                MessageBox.Show("Plese Fill all the Fields!");

            }
            else
            {
                DL dL = new DL();
                dL.UpdateClothdetails(P_Id, AR,CW,QL,SL);

            }
        }
        public void CheckdeletePro(string P_Id)
        {
            if (P_Id == "")
            {
                MessageBox.Show("Please fill all the fields!");
            }
            else
            {
                DL dL = new DL();
                dL.deleteProd(P_Id);
            }
        }
        public void checkviewcust(string C_Id)
        {
            if (C_Id=="")
            {
                MessageBox.Show("Plaese Fill the box!");
            }
            else
            {
                DL dL=new DL();
                dL.viewcustomer(C_Id);
            }
        }
        public void checkviewprddet(string P_Id)
        {
            if(P_Id =="")
            {
                MessageBox.Show("Please fill the box");
            }
            else
            {
                DL dl = new DL();
                dl.viewproddet(P_Id);
            }
        }
        public void checkviewclothdet(string P_id)
        {
            if (P_id == "")
            {
                MessageBox.Show("Plese Fill the box");
            }
            else
            {
                DL dL=new DL();
                dL.viewclothdet(P_id);
            }
        }
    }
    
}
