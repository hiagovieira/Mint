using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ApplicTestModule.Data
{
    public class Zone5
    {
        public Zone5(byte[] _nbrNipple, List<Zone5_IdTag> _listId)
        {
            NbrNipple = _nbrNipple;
            ListId = _listId;
        }

        byte[] nbrNipple;

        public byte[] NbrNipple
        {
            get { return nbrNipple; }
            set { nbrNipple = value; }
        }

        List<Zone5_IdTag> listId;

        public List<Zone5_IdTag> ListId
        {
            get { return listId; }
            set { listId = value; }
        }

    }
}

