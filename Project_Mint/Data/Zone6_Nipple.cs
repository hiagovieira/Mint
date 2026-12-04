using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Project_Mint.Data
{
    public class Zone6_Nipple
    {

        public Zone6_Nipple(byte[] _idDB, byte[] _bVide)
        {
            IdBD = _idDB;
            BVide = _bVide;
        }       

        byte[] idBD;

        public byte[] IdBD
        {
            get { return idBD; }
            set { idBD = value; }
        }

        byte[] bVide;

        public byte[] BVide
        {
            get { return bVide; }
            set { bVide = value; }
        }

    }
}

