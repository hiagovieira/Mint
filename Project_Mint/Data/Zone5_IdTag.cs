using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ApplicTestModule.Data
{
    public class Zone5_IdTag
    {
        public Zone5_IdTag(byte[] _rfid,int _tagTournee,byte[] _ptrNipple)
        {
            Rfid = _rfid;
            TagTournee = _tagTournee;
            PtrNipple = _ptrNipple;
        }

        byte[] rfid;

        public byte[] Rfid
        {
            get { return rfid; }
            set { rfid = value; }
        }


        int tagTournee;

        public int TagTournee
        {
            get { return tagTournee; }
            set { tagTournee = value; }
        }

        byte[] ptrNipple;

        public byte[] PtrNipple
        {
            get { return ptrNipple; }
            set { ptrNipple = value; }
        }

    }
}

