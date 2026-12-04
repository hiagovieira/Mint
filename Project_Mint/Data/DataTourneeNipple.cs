using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Project_Mint.Data
{
    public class DataTourneeNipple
    {
        public DataTourneeNipple(int _NumOrdreNipple, int _QtyNom, int _IdNipple)
        {
            NumOrdreNipple = _NumOrdreNipple;
            QtyNom = _QtyNom;
            IdNipple = _IdNipple;
        }

        int numOrdreNipple;

        public int NumOrdreNipple
        {
            get { return numOrdreNipple; }
            set { numOrdreNipple = value; }
        }

        int qtyNom;

        public int QtyNom
        {
            get { return qtyNom; }
            set { qtyNom = value; }
        }

        private int idNipple;

        public int IdNipple
        {
            get { return idNipple; }
            set { idNipple = value; }
        }
    }
}

