using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Project_Mint.Data
{
    public class DataTourneeComp
    {
        public DataTourneeComp(int _NumOrdreComp, int _NbrNipple, List<DataTourneeNipple> _ListDataTourneeNipple, int _IdComp)
        {
            NumOrdreComp = _NumOrdreComp;
            NbrNipple = _NbrNipple;
            ListDataTourneeNipple = _ListDataTourneeNipple;
            IdComp = _IdComp;
        }

        int numOrdreComp;

        public int NumOrdreComp
        {
            get { return numOrdreComp; }
            set { numOrdreComp = value; }
        }

        int nbrNipple;

        public int NbrNipple
        {
            get { return nbrNipple; }
            set { nbrNipple = value; }
        }

        List<DataTourneeNipple> listDataTourneeNipple;

        public List<DataTourneeNipple> ListDataTourneeNipple
        {
            get { return listDataTourneeNipple; }
            set { listDataTourneeNipple = value; }
        }

        private int idComp;

        public int IdComp
        {
            get { return idComp; }
            set { idComp = value; }
        }
    }
}

