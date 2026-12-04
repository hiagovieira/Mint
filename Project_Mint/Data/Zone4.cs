using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ApplicTestModule.Data
{
    public class Zone4
    {

        public Zone4(int _nbrPoint, int _nbrMach,List<Zone4_Machinery> _listMach, List<Zone4_Component> _listComp, List<Zone4_Graisseur> _listGr)
        {
            NbrNipples = _nbrPoint;
            NbrMach = _nbrMach;
            ListMach = _listMach;
            ListComp = _listComp;
            ListGraisseur = _listGr;
        }

        int nbrNipples;

        public int NbrNipples
        {
            get { return nbrNipples; }
            set { nbrNipples = value; }
        }

        int nbrMach;

        public int NbrMach
        {
            get { return nbrMach; }
            set { nbrMach = value; }
        }

        List<Zone4_Machinery> listMach;

        public List<Zone4_Machinery> ListMach
        {
            get { return listMach; }
            set { listMach = value; }
        }

        List<Zone4_Component> listComp;

        public List<Zone4_Component> ListComp
        {
            get { return listComp; }
            set { listComp = value; }
        }

        List<Zone4_Graisseur> listGraisseur;

        public List<Zone4_Graisseur> ListGraisseur
        {
            get { return listGraisseur; }
            set { listGraisseur = value; }
        }
    }
}

