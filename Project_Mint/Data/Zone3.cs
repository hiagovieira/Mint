using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ApplicTestModule.Data
{
    public class Zone3
    {
        public Zone3(int _nbrMach, List<Zone3_Machinery> _listMach, List<Zone3_Component> _listComp, List<Zone3_Graisseur> _listGraisseur)
        {
            NbrMach = _nbrMach;
            ListMach = _listMach;
            ListComp = _listComp;
            ListGraisseur = _listGraisseur;
        }

        int nbrMach;

        public int NbrMach
        {
            get { return nbrMach; }
            set { nbrMach = value; }
        }

        List<Zone3_Machinery> listMach;

        internal List<Zone3_Machinery> ListMach
        {
            get { return listMach; }
            set { listMach = value; }
        }

        List<Zone3_Component> listComp;

        internal List<Zone3_Component> ListComp
        {
            get { return listComp; }
            set { listComp = value; }
        }

        List<Zone3_Graisseur> listGraisseur;

        internal List<Zone3_Graisseur> ListGraisseur
        {
            get { return listGraisseur; }
            set { listGraisseur = value; }
        }

    }
}

