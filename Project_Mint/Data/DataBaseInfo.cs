using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Project_Mint.Data
{
    public class DataBaseInfo
    {
        public DataBaseInfo(int _Rfid, int _PosBloc, int _FlagTournee, int _NumOrdreMach, int _NumOrdreComp, int _NumOrdreNipple)
        {
            Rfid = _Rfid;
            PosBloc = _PosBloc;
            FlagTournee = _FlagTournee;
            NumOrdreMach = _NumOrdreMach;
            NumOrdreComp = _NumOrdreComp;
            NumOrdreNipple = _NumOrdreNipple;
        }

        int rfid;

        public int Rfid
        {
            get { return rfid; }
            set { rfid = value; }
        }

        int posBloc;

        public int PosBloc
        {
            get { return posBloc; }
            set { posBloc = value; }
        }

        int flagTournee;

        public int FlagTournee
        {
            get { return flagTournee; }
            set { flagTournee = value; }
        }

        int numOrdreMach;

        public int NumOrdreMach
        {
            get { return numOrdreMach; }
            set { numOrdreMach = value; }
        }

        int numOrdreComp;

        public int NumOrdreComp
        {
            get { return numOrdreComp; }
            set { numOrdreComp = value; }
        }

        int numOrdreNipple;

        public int NumOrdreNipple
        {
            get { return numOrdreNipple; }
            set { numOrdreNipple = value; }
        }

    }
}

