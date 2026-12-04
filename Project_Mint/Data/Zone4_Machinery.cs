using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ApplicTestModule.Data
{
    public class Zone4_Machinery
    {

        public Zone4_Machinery(int _idMach, byte _machExec, byte[] _ptrPrec, byte[] _ptrNext, byte[] _ptrData, int _nbrComp, List<Adresse> _listAdrComp, List<Id> _listIdComp)
        {
            IdMach = _idMach;
            MachExec = _machExec;
            PtrPrec = _ptrPrec;
            PtrNext = _ptrNext;
            PtrData = _ptrData;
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

        byte machExec;

        public byte MachExec
        {
            get { return machExec; }
            set { machExec = value; }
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

        byte[] ptrData;

        public byte[] PtrData
        {
            get { return ptrData; }
            set { ptrData = value; }
        }

        int nbrComp;

        public int NbrComp
        {
            get { return nbrComp; }
            set { nbrComp = value; }
        }

        List<Adresse> listAdrComp;

        public List<Adresse> ListAdrComp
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

        public int GetByte(Zone4_Machinery m)
        {
            return 11 + (m.NbrComp * 3);
        }
    }
}

