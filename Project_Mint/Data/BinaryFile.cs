using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Data;

namespace Project_Mint.Data
{
    class BinaryFile
    {
        private string chaine = "";
        private string path = @"C:\file.bin";

        public void Write()
        {
            FileStream fs = new FileStream(path, FileMode.Create);
            //byte[] array = System.Text.Encoding.Default.GetBytes(chaine);

            /* Pour l'exemple ici, on va indiquer juste avant d'écrire la chaine 
             * dans le fichier, la taille que celle ci fait. 
             * Cette taille sera représentée sous la forme suivante : 
             * 0x00 Length (entier) 0x00 */
            //int length = array.Length;
            ////On décompose notre entier en plusieurs bytes (un entier fait 4 octets) 
            //byte b1 = (byte)(length >> 24);
            //byte b2 = (byte)((length << 8) >> 24);
            //byte b3 = (byte)((length << 16) >> 24);
            //byte b4 = (byte)((length << 24) >> 24);

            //On écrit cette petite informations au début du fichier 
            fs.WriteByte(0x00);
            fs.WriteByte(11);
            fs.WriteByte(0x00);

            fs.Close();

        }

        public FileStream WriteZone1(int TypeGraisse,string NomPompe)
        {
            FileStream fs = new FileStream(path, FileMode.Create);

            fs.WriteByte(0xFF);//Consitance programme, ne pas écrire dedans
            fs.WriteByte(Convert.ToByte(DateTime.Now.Year.ToString().Substring(2)));//Année de la dernière synchro
            fs.WriteByte(Convert.ToByte(DateTime.Now.Month.ToString()));//Mois de la dernière synchro
            fs.WriteByte(Convert.ToByte(DateTime.Now.Day.ToString()));//Jour de la dernière synchro
            fs.WriteByte(Convert.ToByte(DateTime.Now.Hour.ToString()));//Heure de la dernière synchro
            fs.WriteByte(Convert.ToByte(DateTime.Now.Minute.ToString()));//Minute de la dernière synchro
            fs.WriteByte(Convert.ToByte(DateTime.Now.Second.ToString()));//Seconde de la dernière synchro
            fs.WriteByte(Convert.ToByte(TypeGraisse));//Type de graisse (la pompe doit connaître le nom de la graisse ?)
            //Adresse de la 1è machine sur le site (Zone 3)
            fs.WriteByte(0x02);
            fs.WriteByte(0x70);
            fs.WriteByte(0x32);
            //Addresse du début des données tournée
            fs.WriteByte(0x02);
            fs.WriteByte(0x80);
            fs.WriteByte(0x00);
            //Adresse de la liste (TagID, addresse)
            fs.WriteByte(0x02);
            fs.WriteByte(0x90);
            fs.WriteByte(0x00);
            //Adresse du début du journal
            fs.WriteByte(0x02);
            fs.WriteByte(0xA0);
            fs.WriteByte(0x00);
            fs.WriteByte(Convert.ToByte(NomPompe.Length));//Longueur du nom de la pompe
            fs.WriteByte(Convert.ToByte(NomPompe.ToString())); //Nom de la pompe

            return fs;
        }

        public FileStream WriteZone2()
        {
            FileStream fs = new FileStream(path, FileMode.Create);

            //Taille de l'image (logo MINT) (153,600 octets)
            fs.WriteByte(0x02);
            fs.WriteByte(0x58);
            fs.WriteByte(0x00);
            //...

            return fs;
        }

        public FileStream WriteZone3()
        {
            MINTDataSetTableAdapters.CONFIGTableAdapter taConfig = new Project_Mint.MINTDataSetTableAdapters.CONFIGTableAdapter();
            MINTDataSet.CONFIGDataTable dtConfig = new MINTDataSet.CONFIGDataTable();
            FileStream fs = new FileStream(path, FileMode.Create);

            taConfig.Fill(dtConfig);
            foreach (DataRow dr in dtConfig)
            {
                fs.WriteByte(0x00);//Taille message de sécurité 1
                fs.WriteByte(0x08);
                fs.WriteByte(Convert.ToByte(dr["MsgLvl1"].ToString()));//Message de sécurité 1

                fs.WriteByte(0x00);//Taille message de sécurité 2
                fs.WriteByte(0x08);
                fs.WriteByte(Convert.ToByte(dr["MsgLvl2"].ToString()));//Message de sécurité 2

                fs.WriteByte(0x00);//Taille message de sécurité 3
                fs.WriteByte(0x08);
                fs.WriteByte(Convert.ToByte(dr["MsgLvl3"].ToString()));//Message de sécurité 3

                fs.WriteByte(0x00);//Taille message de sécurité 4
                fs.WriteByte(0x08);
                fs.WriteByte(Convert.ToByte(dr["MsgLvl4"].ToString()));//Message de sécurité 4

                fs.WriteByte(0x00);//Taille message de sécurité 5
                fs.WriteByte(0x08);
                fs.WriteByte(Convert.ToByte(dr["MsgLvl5"].ToString()));//Message de sécurité 5


            }

            

            return fs;
        }

        public FileStream WriteZone4()
        {
            FileStream fs = new FileStream(path, FileMode.Create);


            return fs;
        }

        public FileStream WriteZone5()
        {
            FileStream fs = new FileStream(path, FileMode.Create);


            return fs;
        }

        public FileStream WriteZone6()
        {
            FileStream fs = new FileStream(path, FileMode.Create);


            return fs;
        }
        
        public FileStream WriteTest()
        {
            FileStream fs = new FileStream(path, FileMode.Create);

            fs.WriteByte(0x00);//Taille message de sécurité 4
            fs.WriteByte(0x08);

            return fs;
        }

        public string Read()
        {
            /* Bien qu'écrire simplement la chaine dans le fichier nous aurait permis 
             * d'en connaître la taille exacte du premier coup, on a ici créé un petit 
             * header pour couvrir tout l'exemple. Ce header contient la taille que fait 
             * le tableau de bytes contenant la chaine. Nous allons maintenant nous en servir. */
            FileStream fs = new FileStream(path, FileMode.Open);

            /* On sait que le 1er byte doit être 0x00, on va le vérifier pour être sûr d'avoir 
             * ouvert le bon fichier. */
            if (fs.ReadByte() != 0x00)
            {
                fs.Close();
                return null;
            }

            //Ce qui suit est une suite de 4 octets indiquant la taille du tableau de bytes... 
            byte[] array = new byte[4];
            fs.Read(array, 0, 4);
            //Evident quand on sait manipuler les bits... 
            int length = array[0] << 24 | array[1] << 16 | array[2] << 8 | array[3];

            /* Pour l'exemple ici nous utilisons Seek qui permet d'indiquer au pointeur de fichier 
             * (celui qui va le lire et indique la position dans le fichier) où il se trouve. */
            fs.Seek(6, SeekOrigin.Begin);

            array = new byte[length];
            //On lit ce qui reste du fichier en en connaissant la taille exacte... 
            fs.Read(array, 0, length);
            //On a fini de lire dans notre fichier... On libère les ressources 
            fs.Close();

            return System.Text.Encoding.Default.GetString(array);

            //Même remarque que tout à l'heure, mais pour BinaryReader et StreamReader. 
        } 
    }
}

