using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Project_Mint.Data
{
    public class DataTourneeMach
    {
        public DataTourneeMach(int _NumOrdreMach, int _NbrComp, List<DataTourneeComp> _ListDataTourneeComp, int _IdMach)
        {
            NumOrdreMach = _NumOrdreMach;
            NbrComp = _NbrComp;
            ListDataTourneeComp = _ListDataTourneeComp;
            IdMach = _IdMach;
        }

        int numOrdreMach;

        public int NumOrdreMach
        {
            get { return numOrdreMach; }
            set { numOrdreMach = value; }
        }

        int nbrComp;

        public int NbrComp
        {
            get { return nbrComp; }
            set { nbrComp = value; }
        }

        List<DataTourneeComp> listDataTourneeComp;

        public List<DataTourneeComp> ListDataTourneeComp
        {
            get { return listDataTourneeComp; }
            set { listDataTourneeComp = value; }
        }

        private int idMach;

        public int IdMach
        {
            get { return idMach; }
            set { idMach = value; }
        }
    }
}

