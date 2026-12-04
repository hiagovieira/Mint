using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ApplicTestModule.Data
{
    public class Zone3_Machinery
    {
        public Zone3_Machinery(int _idMach, byte[] _ptrPrec, byte[] _ptrNext, int _longName, byte[] _machName, int _nbrComp, List<Adresse> _listAdrComp, List<Id> _listIdComp)
        {
            IdMach = _idMach;
            PtrPrec = _ptrPrec;
            PtrNext = _ptrNext;
            LongName = _longName;
            MachName = _machName;
            NbrComp = _nbrComp;
            ListAdrComp = _listAdrComp;
            ListIdComp = _listIdComp;
        }
        int idMach;

        public int IdMach
        {
            get { return idMach; }
            set { idMach = value; }
        }

        byte[] ptrPrec;

        public byte[] PtrPrec
        {
            get { return ptrPrec; }
            set { ptrPrec = value; }
        }

        byte[] ptrNext;

        public byte[] PtrNext
        {
            get { return ptrNext; }
            set { ptrNext = value; }
        }

        int longName;

        public int LongName
        {
            get { return longName; }
            set { longName = value; }
        }

        byte[] machName;

        public byte[] MachName
        {
            get { return machName; }
            set { machName = value; }
        }

        int nbrComp;

        public int NbrComp
        {
            get { return nbrComp; }
            set { nbrComp = value; }
        }

        List<Adresse> listAdrComp;

        internal List<Adresse> ListAdrComp
        {
            get { return listAdrComp; }
            set { listAdrComp = value; }
        }

        List<Id> listIdComp;

        public List<Id> ListIdComp
        {
            get { return listIdComp; }
            set { listIdComp = value; }
        }

        public int GetByte(Zone3_Machinery m)
        {
            return 8 + m.LongName + (m.NbrComp * 3);
        }
    }
}

