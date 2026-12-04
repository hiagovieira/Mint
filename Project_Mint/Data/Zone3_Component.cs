using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ApplicTestModule.Data
{
     public class Zone3_Component
    {
         public Zone3_Component(int _refMach, int _idComp, byte[] _ptrPrec, byte[] _ptrNext, byte[] _ptrMach, byte[] _ptrInfoSec, int _longNom, byte[] _nomComp, int _nbrGraisseur, List<Adresse> _adrGraisseur, List<Id> _listIdGraisseur)
        {
            RefMach = _refMach;
            IdComp = _idComp;
            PtrPrec = _ptrPrec;
            PtrNext = _ptrNext;
            PtrMach = _ptrMach;
            PtrInfoSec = _ptrInfoSec;
            LongNomComp = _longNom;
            NomComp = _nomComp;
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

        byte[] ptrMach;

        public byte[] PtrMach
        {
            get { return ptrMach; }
            set { ptrMach = value; }
        }

        byte[] ptrInfoSec;

        public byte[] PtrInfoSec
        {
            get { return ptrInfoSec; }
            set { ptrInfoSec = value; }
        }

        int longNomComp;

        public int LongNomComp
        {
            get { return longNomComp; }
            set { longNomComp = value; }
        }

        byte[] nomComp;

        public byte[] NomComp
        {
            get { return nomComp; }
            set { nomComp = value; }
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

        public int GetByte(Zone3_Component c)
        {
            return 14 + c.LongNomComp + (c.NbrGraisseur * 3);
        }
    }
}

