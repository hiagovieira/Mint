using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Project_Mint.Data
{
    public class MemoryRegions
    {
        private char _Type;

        public char Type
        {
            get { return _Type; }
            set { _Type = value; }
        }

        private long _Address;

        public long Address
        {
            get { return _Address; }
            set { _Address = value; }
        }

        private long _Size;

        public long Size
        {
            get { return _Size; }
            set { _Size = value; }
        }
    }
}

