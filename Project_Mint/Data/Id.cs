using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ApplicTestModule.Data
{
    public class Id
    {
        public Id(int _id)
        {
            Id1 = _id;
        }

        int id;

        public int Id1
        {
            get { return id; }
            set { id = value; }
        }

    }
}

