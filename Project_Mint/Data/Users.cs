using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace Project_Mint.Data
{
    public class Users
    {
        #region data
        string login;

        public string Login
        {
            get { return login; }
            set { login = value; }
        }
        string password;

        public string Password
        {
            get { return password; }
            set { password = value; }
        }
        int groupe;

        public int Groupe
        {
            get { return groupe; }
            set { groupe = value; }
        }
        string status;

        public string Status
        {
            get { return status; }
            set { status = value; }
        }
        #endregion

        public static Users CheckUserDB(string login)
        {
            Users newUser = null;

            MINTDataSetTableAdapters.USERSTableAdapter TableAdapterUsers = new Project_Mint.MINTDataSetTableAdapters.USERSTableAdapter();
            MINTDataSet.USERSDataTable TableUsers = new MINTDataSet.USERSDataTable();

            TableUsers = TableAdapterUsers.GetDataBy(login.ToString());
            if (TableUsers.Rows.Count != 0)
            {
                foreach (DataRow dr in TableUsers.Rows)
                {
                    newUser = new Users();
                    newUser.Login = dr["Login"].ToString();
                    newUser.Password = dr["Password"].ToString();
                    newUser.Groupe = Int32.Parse(dr["GroupesID"].ToString());
                    newUser.Status = dr["Status"].ToString();
                }
            }
            return newUser;
        }
    }
}

