using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ApplicTestModule.Data
{
    public class Zone4_Component
    {
        public Zone4_Component(int _refMach, int _idComp, byte _compExec, byte[] _ptrPrec, byte[] _ptrNext, byte[] _ptrData, byte[] _ptrMach, int _nbrGraisseur, List<Adresse> _adrGraisseur, List<Id> _listIdGraisseur)
        {
            RefMach = _refMach;
            IdComp = _idComp;
            CompExec = _compExec;
            PtrPrec = _ptrPrec;
            PtrNext = _ptrNext;
            PtrData = _ptrData;
            PtrMach = _ptrMach;
            NbrGraisseur = _nbrGraisseur;
            AdrGraisseur = _adrGraisseur;
            ListIdGraisseur = _listIdGraisseur;
        }

        int refMach;

        public int RefMach
        {
            get { return refMach; }
            set { refMach = value; }
        }

        int idComp;

        public int IdComp
        {
            get { return idComp; }
            set { idComp = value; }
        }

        byte compExec;

        public byte CompExec
        {
            get { return compExec; }
            set { compExec = value; }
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

        byte[] ptrMach;

        public byte[] PtrMach
        {
            get { return ptrMach; }
            set { ptrMach = value; }
        }

        int nbrGraisseur;

        public int NbrGraisseur
        {
            get { return nbrGraisseur; }
            set { nbrGraisseur = value; }
        }

        List<Adresse> adrGraisseur;

        internal List<Adresse> AdrGraisseur
        {
            get { return adrGraisseur; }
            set { adrGraisseur = value; }
        }

        List<Id> listIdGraisseur;

        public List<Id> ListIdGraisseur
        {
            get { return listIdGraisseur; }
            set { listIdGraisseur = value; }
        }

        public int GetByte(Zone4_Component c)
        {
            return 14 + (c.NbrGraisseur * 3);
        }
    }
}

