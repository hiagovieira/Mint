using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Data;
using System.Windows.Forms;

namespace Project_Mint.Data
{
    class FonctionGlobale
    {

        public void WriteLog(Users u,string logfunction,string comment)
        {
            MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
            MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();
            DateTime dt = DateTime.Now;

            try
            {
                taConfig.Fill(dtConfig);
                foreach (DataRow dr in dtConfig)
                {
                    string chemin = dr["LogPath"].ToString() + @"\LogFile\" + dt.Day+"-"+dt.Month+"-"+dt.Year + ".txt";

                    StreamWriter monStreamWriter = new StreamWriter(chemin.ToString(),true);
                    monStreamWriter.WriteLine(DateTime.Now.ToString() + "       " + u.Login.ToString() + "       " + logfunction.ToString());
                    monStreamWriter.Close();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }

        public void CreateDirectory()
        {
            try
            {
                MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
                MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();

                taConfig.Fill(dtConfig);
                foreach (DataRow dr in dtConfig)
                {
                    if (!Directory.Exists(dr["LogPath"].ToString() + @"\LogFile\")) Directory.CreateDirectory(dr["LogPath"].ToString() + @"\LogFile\");
                }
            }
            catch (Exception ex) { ex.ToString(); }//MessageBox.Show("Veuillez introduire un autre chemin de log dans la configuration"); }
        }
    }
}

