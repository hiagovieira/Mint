using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ApplicTestModule.Data
{
    public class Adresse
    {
        public Adresse(byte[] _adr)
        {
            Adr = _adr;
        }

        byte[] adr;

        public byte[] Adr
        {
            get { return adr; }
            set { adr = value; }
        }

        public byte[] ConvertToAdr(string _adr)
        {
            int inVal = System.Int32.Parse(_adr, System.Globalization.NumberStyles.HexNumber);
            byte[] b = new byte[3];
            b[0] = (byte)(inVal >> 16);
            b[1] = (byte)(inVal >> 8);
            b[2] = (byte)(inVal);

            return b;
        }
    }
}

