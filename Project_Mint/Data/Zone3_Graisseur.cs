using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ApplicTestModule.Data
{
    public class Zone3_Graisseur
    {
        public Zone3_Graisseur(int _refComp,int _idGraisseur,byte[] _ptrPrec,byte[] _ptrNext, byte[] _ptrComp,byte[] _IdGraisseurBD,byte[] _IdRFID,int _typeGraisse,byte[] _pressMax,int _longNom,byte[] _nomGraisseur)
        {
            RefComp = _refComp;
            IdGraisseur = _idGraisseur;
            PtrPrec = _ptrPrec;
            PtrNext = _ptrNext;
            PtrComp = _ptrComp;
            IdGraisseurBD = _IdGraisseurBD;
            IdRFID = _IdRFID;
            TypeGraisse = _typeGraisse;
            PressMax = _pressMax;
            LongNomGraisseur = _longNom;
            NomGraisseur = _nomGraisseur;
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

        byte[] ptrComp;

        public byte[] PtrComp
        {
            get { return ptrComp; }
            set { ptrComp = value; }
        }

        byte[] idGraisseurBD;

        public byte[] IdGraisseurBD
        {
            get { return idGraisseurBD; }
            set { idGraisseurBD = value; }
        }

        byte[] idRFID;

        public byte[] IdRFID
        {
            get { return idRFID; }
            set { idRFID = value; }
        }

        int typeGraisse;

        public int TypeGraisse
        {
            get { return typeGraisse; }
            set { typeGraisse = value; }
        }

        byte[] pressMax;

        public byte[] PressMax
        {
            get { return pressMax; }
            set { pressMax = value; }
        }

        int longNomGraisseur;

        public int LongNomGraisseur
        {
            get { return longNomGraisseur; }
            set { longNomGraisseur = value; }
        }

        byte[] nomGraisseur;

        public byte[] NomGraisseur
        {
            get { return nomGraisseur; }
            set { nomGraisseur = value; }
        }

        public int GetByte(Zone3_Graisseur g)
        {            
            return 21+g.LongNomGraisseur;
        }
    }
}

