using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ApplicTestModule.Data
{
    public class Zone4_Graisseur
    {
        public Zone4_Graisseur(int _refComp, int _idGraisseur, byte _grExec, byte[] _ptrPrec, byte[] _ptrNext, byte[] _ptrData, byte[] _ptrComp, byte[] _qtyGr)
        {
            RefComp = _refComp;
            IdGraisseur = _idGraisseur;
            GrExec = _grExec;
            PtrPrec = _ptrPrec;
            PtrNext = _ptrNext;
            PtrData = _ptrData;
            PtrComp = _ptrComp;
            QtyGr = _qtyGr;
        }

        int refComp;

        public int RefComp
        {
            get { return refComp; }
            set { refComp = value; }
        }

        int idGraisseur;

        public int IdGraisseur
        {
            get { return idGraisseur; }
            set { idGraisseur = value; }
        }

        byte grExec;

        public byte GrExec
        {
            get { return grExec; }
            set { grExec = value; }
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

        byte[] ptrComp;

        public byte[] PtrComp
        {
            get { return ptrComp; }
            set { ptrComp = value; }
        }

        byte[] qtyGr;

        public byte[] QtyGr
        {
            get { return qtyGr; }
            set { qtyGr = value; }
        }

        public int GetByte(Zone4_Graisseur g)
        {
            return 16;
        }
    }
}

