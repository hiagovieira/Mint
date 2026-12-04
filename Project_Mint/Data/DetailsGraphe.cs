using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Project_Mint.Data
{
    public class DetailsGraphe
    {
        public DetailsGraphe(int _index, string _nomPlanif,int _pointsRealise,int _pointsNonRealise,int _pointsRetard,int _pointsPlanifie,
            int _tempsGraissage, decimal _qtyConsomme, decimal _qtyAConsomme,DateTime _dateReal)
        {
            Index = _index;
            NomPlanif = _nomPlanif;
            PointsRealise = _pointsRealise;
            PointsNonRealise = _pointsNonRealise;
            PointsRetard = _pointsRetard;
            PointsPlanifie = _pointsPlanifie;
            TempsGraissage = _tempsGraissage;
            QtyConsomme = _qtyConsomme;
            QtyAConsomme = _qtyAConsomme;
            DateReal = _dateReal;
        }

        int index;

        public int Index
        {
            get { return index; }
            set { index = value; }
        }

        string nomPlanif;

        public string NomPlanif
        {
            get { return nomPlanif; }
            set { nomPlanif = value; }
        }

        int pointsRealise;

        public int PointsRealise
        {
            get { return pointsRealise; }
            set { pointsRealise = value; }
        }

        int pointsNonRealise;

        public int PointsNonRealise
        {
            get { return pointsNonRealise; }
            set { pointsNonRealise = value; }
        }

        int pointsRetard;

        public int PointsRetard
        {
            get { return pointsRetard; }
            set { pointsRetard = value; }
        }

        int pointsPlanifie;

        public int PointsPlanifie
        {
            get { return pointsPlanifie; }
            set { pointsPlanifie = value; }
        }

        int tempsGraissage;

        public int TempsGraissage
        {
            get { return tempsGraissage; }
            set { tempsGraissage = value; }
        }

        decimal qtyConsomme;

        public decimal QtyConsomme
        {
            get { return qtyConsomme; }
            set { qtyConsomme = value; }
        }

        decimal qtyAConsomme;

        public decimal QtyAConsomme
        {
            get { return qtyAConsomme; }
            set { qtyAConsomme = value; }
        }

        DateTime dateReal;

        public DateTime DateReal
        {
            get { return dateReal; }
            set { dateReal = value; }
        }

    }
}

