using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Resources;
using System.Collections;
using Excel = Microsoft.Office.Interop.Excel;
using Microsoft.Office.Interop.Excel;
//using Microsoft.SqlServer.Management.Smo;
using System.Xml.Linq;

namespace Project_Mint
{
    public partial class Debug : Form
    {
        public string resxPath = "";
        public Debug()
        {
            InitializeComponent();

            InitListBox();
        }

        public void InitListBox()
        {
            listBoxResx.Items.Clear();

            string exePath = System.Reflection.Assembly.GetEntryAssembly().Location;

            resxPath = "";

            string[] parts = exePath.Split('\\');

            for (int i = 0; i < parts.Length - 3; i++)
            {
                resxPath += parts[i] + "\\";
            }

            string[] pdfFiles = GetFileNames(resxPath, "*.fr" + ".resx");

            foreach(string pdf in pdfFiles)
            {
                listBoxResx.Items.Add(pdf);
            }
        }

        private string[] GetFileNames(string path, string filter)
        {
            string[] files = Directory.GetFiles(path, filter);
            for(int i = 0; i < files.Length; i++)
                files[i] = Path.GetFileName(files[i]);
            return files;
        }

        private void buttonRefresh_Click(object sender, EventArgs e)
        {
            InitListBox();
        }

        private void buttonSelectAll_Click(object sender, EventArgs e)
        {
            bool selectall = (listBoxResx.SelectedItems.Count == listBoxResx.Items.Count) ? true : false;
            {
                for (int i = 0; i < listBoxResx.Items.Count; i++)
                {
                    listBoxResx.SetSelected(i, !selectall);
                }
            }
        }

        private void buttonExportXLS_Click(object sender, EventArgs e)
        {

            Excel.Application excelApp = null;
            Excel.Workbook workbook = null;
            Excel.Sheets sheets = null;
            Excel.Worksheet newSheet = null;


            if (resxPath == "")
            {
                MessageBox.Show(Project_Mint.Data.UiTranslation.Text("Aucun fichier RESX", "Nenhum arquivo RESX"));
                return;
            }

            /*
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Execl files (*.xls)|*.xls";

            saveFileDialog.InitialDirectory = resxPath;
            saveFileDialog.FilterIndex = 0;
            saveFileDialog.RestoreDirectory = true;
            saveFileDialog.CreatePrompt = true;
            saveFileDialog.FileName = null;
            saveFileDialog.Title = Project_Mint.Data.UiTranslation.Text("Save path of the file to be exported", "Escolha onde salvar o arquivo exportado");
            */

           //if (saveFileDialog.ShowDialog() != DialogResult.OK) return;

            // 28/02/2017 DSO : System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.CreateSpecificCulture("en-US");
            excelApp = new Microsoft.Office.Interop.Excel.Application();
            workbook = excelApp.Workbooks.Add(1);
            sheets = workbook.Sheets;



            /*
            System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.CreateSpecificCulture("en-US");
            excelApp = new Microsoft.Office.Interop.Excel.Application();
            workbook = excelApp.Workbooks.Open(saveFileDialog.FileName, 0, false, 5, "", "",
                                                false, XlPlatform.xlWindows, "",
                                                true, false, 0, true, false, false);

            newSheet = (Excel.Worksheet)workbook.ActiveSheet;
            /*
            int cpt=1, cpt2 = 1;
            for (int i = 11; i < newSheet.Rows.Count; i++)
            {
                Excel.Range range = newSheet.get_Range("A" + i.ToString(), "L" + i.ToString());
            */
            Dictionary<string, string> dicEN = new Dictionary<string,string>();
            Dictionary<string, string> dicBR = new Dictionary<string,string>();

            int s = 1;
            foreach (string sel in listBoxResx.SelectedItems)
            {
                  // Create a ResXResourceReader for the file items.resx.
                  ResXResourceReader rsxr_fr = new ResXResourceReader(resxPath + sel);

                  string subsel = sel.Substring(0, sel.Length - 8);
                  dicEN.Clear();
                  ResXResourceReader rsxr_en = new ResXResourceReader(resxPath + subsel + ".en" + ".resx");
                  foreach (DictionaryEntry d in rsxr_en) dicEN.Add(d.Key.ToString(), d.Value.ToString());

                  dicBR.Clear();
                  ResXResourceReader rsxr_br = new ResXResourceReader(resxPath + subsel + ".pt" + ".resx");
                  foreach (DictionaryEntry d in rsxr_br) dicBR.Add(d.Key.ToString(), d.Value.ToString());


                  // Create an IDictionaryEnumerator to iterate through the resources.
                  IDictionaryEnumerator id = rsxr_fr.GetEnumerator();

                  newSheet = ((Excel.Worksheet)sheets[s]);

                  newSheet.Name = subsel;
                  sheets.Add(After: newSheet);
                
                  int l = 1;

                  newSheet.Cells[l, 1] = subsel;
                  newSheet.get_Range("A1", "A1").Font.Bold = true;
                  newSheet.get_Range("A1", "A1").Font.Size = 22;
                  newSheet.get_Range("A1", "A1").Interior.ColorIndex = 19;

                  l++;

                  newSheet.Cells[l, 1] = "Clé";
                //excelApp.get_Range(((Excel.Worksheet)newSheet.Cells[l, 1])
                  
                  int colFR = 2;
                  int colCurrent = colFR+1;
                  int colEN = 0;
                  int colBR = 0;
                  if (checkBoxEN.Checked) 
                      colEN = colCurrent;
                  colCurrent++;

                  if (checkBoxBR.Checked)
                      colBR = colCurrent;
                                     
                  //rng2.Font.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Red);
                  newSheet.Cells[l, 2] = "Fr";
                  if (checkBoxEN.Checked) 
                    newSheet.Cells[l, colEN] = "En";

                  if (checkBoxBR.Checked)
                    newSheet.Cells[l, colBR] = "Br";

                  // STYLE
                  Excel.Range titre2 = newSheet.get_Range("A2", "D2");
                  titre2.Interior.ColorIndex = 19;
                  titre2.Font.Bold = true;
                  titre2.Font.Size = 16;
                  titre2.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                  titre2.Borders.Color = System.Drawing.Color.Black.ToArgb();
                  titre2.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;

                  l++;
                  // Iterate through the resources and display the contents to the console.
                  foreach (DictionaryEntry d in rsxr_fr) 
                  {
                      //  Console.WriteLine(d.Key.ToString() + ":	" + d.Value.ToString());
                      if (!d.Value.ToString().Contains("System.Drawing.Bitmap"))
                      {
                          newSheet.Cells[l, 1] = d.Key.ToString();
                          newSheet.Cells[l, 2] = d.Value.ToString();

                          try
                          {
                              if (checkBoxEN.Checked)
                                  newSheet.Cells[l, colEN] = dicEN[d.Key.ToString()];
                          }
                          catch (Exception ex)
                          {
                              newSheet.Cells[l, colEN] = "<<<<< NOT FOUND >>>>>";
                          }
                          try
                          {
                              if (checkBoxBR.Checked)
                                  newSheet.Cells[l, colBR] = dicBR[d.Key.ToString()];
                          }
                          catch (Exception ex)
                          {
                              newSheet.Cells[l, colBR] = "<<<<< NOT FOUND >>>>>";
                          }
                          l++;
                      }
                      
                  }

                  newSheet.Columns.AutoFit();
                  newSheet.get_Range("E:E", System.Type.Missing).EntireColumn.ColumnWidth = 50;
                  newSheet.get_Range("D:D", System.Type.Missing).EntireColumn.ColumnWidth = 50;
                  newSheet.get_Range("C:C", System.Type.Missing).EntireColumn.ColumnWidth = 50;
                  newSheet.get_Range("B:B", System.Type.Missing).EntireColumn.ColumnWidth = 50;

                  newSheet.get_Range("B:B").WrapText = true;

                  newSheet.Rows.AutoFit();

                 //Close the reader.
                 rsxr_fr.Close();
                 s++;
            }
            excelApp.Visible = true;
            ((Excel.Worksheet)workbook.Sheets[1]).Activate();
        }

        private void buttonImport_Click(object sender, EventArgs e)
        {
            Excel.Application excelApp = null;
            Excel.Workbook workbook = null;
            Excel.Sheets sheets = null;
            Excel.Worksheet currentSheet = null, firstSheet = null;


            if (resxPath == "")
            {
                MessageBox.Show(Project_Mint.Data.UiTranslation.Text("Aucun fichier RESX", "Nenhum arquivo RESX"));
                return;
            }

            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Excel files (*.xls)|*.xls";
            //ofd.InitialDirectory = resxPath;
            ofd.FilterIndex = 0;
            ofd.RestoreDirectory = true;
            //ofd.CreatePrompt = true;
            ofd.FileName = null;

            ofd.Title = Project_Mint.Data.UiTranslation.Text("Choisissez le fichier d'import de langues svp !", "Selecione o arquivo de importação dos idiomas!");

            if (ofd.ShowDialog() != DialogResult.OK) return;

            string XLSfile = ofd.FileName;

            // 28/02/2017 DSO : System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.CreateSpecificCulture("en-US");
            excelApp = new Microsoft.Office.Interop.Excel.Application();
            workbook = excelApp.Workbooks.Open(XLSfile);
            sheets = workbook.Sheets;

            firstSheet = ((Excel.Worksheet)sheets[1]);

            Excel.Range Rlang = (Excel.Range)firstSheet.Cells[2, 3];
            string lang = Rlang.Value.ToString();
            /*
            System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.CreateSpecificCulture("en-US");
            excelApp = new Microsoft.Office.Interop.Excel.Application();
            workbook = excelApp.Workbooks.Open(saveFileDialog.FileName, 0, false, 5, "", "",
                                                false, XlPlatform.xlWindows, "",
                                                true, false, 0, true, false, false);

            newSheet = (Excel.Worksheet)workbook.ActiveSheet;
            /*
            int cpt=1, cpt2 = 1;
            for (int i = 11; i < newSheet.Rows.Count; i++)
            {
                Excel.Range range = newSheet.get_Range("A" + i.ToString(), "L" + i.ToString());
            */

            string message = "";

            //int s = 1;
            for(int i = 1 ; i <= sheets.Count ; i++)
            {
                currentSheet = ((Excel.Worksheet)sheets[i]);
                string[] names = currentSheet.Name.Split('.');
                string destRESX = names[0] + ".pt.resx"; //" + lang.ToLower() + ".resx";

                int r = 3;
                

                if (File.Exists(resxPath + destRESX))
                {
                    message += "Existe : " + resxPath + destRESX + Environment.NewLine;
                }
                else
                {
                    File.Copy(resxPath + currentSheet.Name, resxPath + destRESX);
                    
                    /*
                    var elementToBeEdited = from xle in xDoc.Element("root").Elements("data") where xle.Attribute("name").Value == lblKey.Text select xle;

                    if (elementToBeEdited != null && elementToBeEdited.Count() > 0)
                    {
                        //Updating the new value
                        elementToBeEdited.First().SetElementValue("value", HttpUtility.HtmlDecode(txtValue.Text));

                        //Checking if there is a comment node, if no then adding a new comment node.
                        if (elementToBeEdited.First().Element("comment") == null && !string.IsNullOrEmpty(txtComment.Text))
                        {
                            elementToBeEdited.First().Add(new XElement("comment", HttpUtility.HtmlDecode(txtComment.Text)));
                        }
                        else if (elementToBeEdited.First().Element("comment") != null && !string.IsNullOrEmpty(txtComment.Text))
                        {
                            //If comment node is present then updating the comment node.
                            elementToBeEdited.First().SetElementValue("comment", HttpUtility.HtmlDecode(txtComment.Text));
                        }
                        //Finally saving the Resource file.
                        xDoc.Save(theFileName);
                    }
                     * */


                    XDocument xDoc = XDocument.Load(resxPath + destRESX);

                    Excel.Range Rclé = (Excel.Range)currentSheet.Cells[r, 1];
                    while ((Rclé.Value != null) && (Rclé.Value != ""))
                    {
                        Excel.Range RValue = (Excel.Range)currentSheet.Cells[r, 3];
                        if ((RValue.Value != null) && (RValue.Value != ""))
                        {
                            // resx.AddResource(Rclé.Value.ToString(), RValue.Value);
                            string key = Rclé.Value.ToString();
                            string value = RValue.Value.ToString();
                            var elementToBeEdited = from xle in xDoc.Element("root").Elements("data") where xle.Attribute("name").Value == key select xle;
                            elementToBeEdited.First().SetElementValue("value", value);
                        }
                        else
                            message += "Problème : " + destRESX + " : " + Rclé.Value.ToString() + Environment.NewLine;

                        r++;
                        Rclé = (Excel.Range)currentSheet.Cells[r, 1];
                    }

                    xDoc.Save(resxPath + destRESX);

                }
                /*

                // Create a ResXResourceReader for the file items.resx.
                ResXResourceReader rsxr = new ResXResourceReader(resxPath + sel);

                // Create an IDictionaryEnumerator to iterate through the resources.
                IDictionaryEnumerator id = rsxr.GetEnumerator();

                newSheet = ((Excel.Worksheet)sheets[s]);

                newSheet.Name = sel;
                sheets.Add(After: newSheet);

                int l = 1;

                newSheet.Cells[l, 1] = sel;
                newSheet.get_Range("A1", "A1").Font.Bold = true;
                newSheet.get_Range("A1", "A1").Font.Size = 22;
                newSheet.get_Range("A1", "A1").Interior.ColorIndex = 19;

                l++;

                newSheet.Cells[l, 1] = "Clé";
                //excelApp.get_Range(((Excel.Worksheet)newSheet.Cells[l, 1])




                //rng2.Font.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Red);
                newSheet.Cells[l, 2] = "Fr";
                newSheet.Cells[l, 3] = "Br";

                Excel.Range titre2 = newSheet.get_Range("A2", "C2");
                titre2.Interior.ColorIndex = 19;
                titre2.Font.Bold = true;
                titre2.Font.Size = 16;
                titre2.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                titre2.Borders.Color = System.Drawing.Color.Black.ToArgb();
                titre2.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;

                l++;
                // Iterate through the resources and display the contents to the console.
                foreach (DictionaryEntry d in rsxr)
                {
                    //  Console.WriteLine(d.Key.ToString() + ":	" + d.Value.ToString());
                    if (!d.Value.ToString().Contains("System.Drawing.Bitmap"))
                    {
                        newSheet.Cells[l, 1] = d.Key.ToString();
                        newSheet.Cells[l, 2] = d.Value.ToString();
                        l++;
                    }

                }

                newSheet.Columns.AutoFit();
                newSheet.get_Range("C:C", System.Type.Missing).EntireColumn.ColumnWidth =
                    newSheet.get_Range("B:B", System.Type.Missing).EntireColumn.ColumnWidth = 50;

                newSheet.get_Range("B:B").WrapText = true;

                newSheet.Rows.AutoFit();

                //Close the reader.
                rsxr.Close();
                 * */
                //s++;
            }
            if (message.Length > 0)
                MessageBox.Show(message);
            else 
                MessageBox.Show(Project_Mint.Data.UiTranslation.Text("Succès !", "Concluído!"));
        }

        /*
        protected void gvResourceEditor_RowUpdating(object sender, GridViewUpdateEventArgs e)
         
        {
            string theFileName = Server.MapPath("App_LocalResources/Default.aspx.resx");
            Label lblKey = gvResourceEditor.Rows[e.RowIndex].FindControl("lblKey") as Label;
            TextBox txtValue = gvResourceEditor.Rows[e.RowIndex].FindControl("txtValue") as TextBox;
            TextBox txtComment = gvResourceEditor.Rows[e.RowIndex].FindControl("txtComment") as TextBox;
            //Loading the Resource file as an XML.
            XDocument xDoc = XDocument.Load(theFileName);
            //Filtering out key which matches currently updated record.
            var elementToBeEdited = from xle in xDoc.Element("root").Elements("data") where xle.Attribute("name").Value == lblKey.Text select xle;

            if (elementToBeEdited != null && elementToBeEdited.Count() > 0)
            {
                //Updating the new value
                elementToBeEdited.First().SetElementValue("value", HttpUtility.HtmlDecode(txtValue.Text));

                //Checking if there is a comment node, if no then adding a new comment node.
                if (elementToBeEdited.First().Element("comment") == null && !string.IsNullOrEmpty(txtComment.Text))
                {
                    elementToBeEdited.First().Add(new XElement("comment", HttpUtility.HtmlDecode(txtComment.Text)));
                }
                else if (elementToBeEdited.First().Element("comment") != null && !string.IsNullOrEmpty(txtComment.Text))
                {
                    //If comment node is present then updating the comment node.
                    elementToBeEdited.First().SetElementValue("comment", HttpUtility.HtmlDecode(txtComment.Text));
                }
                //Finally saving the Resource file.
                xDoc.Save(theFileName);
            }

            gvResourceEditor.EditIndex = -1;
            LoadData();
        }
         * 
         * */
    }
}

