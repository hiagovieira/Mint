using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Project_Mint
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            Login l = null;
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            l = new Login();
            Application.Idle += delegate { Project_Mint.Data.UiTranslation.ApplyPortugueseLayoutToOpenForms(); };
            foreach (string arg in args)
            {
                if (arg.Contains("debug"))
                {
                    l.debug = true;
                }
            }
            Application.Run(l);
            //Application.

        }
    }
}

