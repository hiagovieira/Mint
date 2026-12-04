using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Project_Mint.Data
{
    public class Zone6
    {
        public Zone6(byte[] _nbr, List<Zone6_Nipple> _list)
        {
            NbrNipple = _nbr;
            ListNipple = _list;
        }

        byte[] nbrNipple;

        public byte[] NbrNipple
        {
            get { return nbrNipple; }
            set { nbrNipple = value; }
        }

        List<Zone6_Nipple> listNipple;

        public List<Zone6_Nipple> ListNipple
        {
            get { return listNipple; }
            set { listNipple = value; }
        }
    }
}

