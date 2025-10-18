using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Project_Mint.Data
{
    public class ComboBoxItem
    {
        public string Text { get; set; }
        public string Value { get; set; }

        public override string ToString()
        {
            return Text;
        }
        public ComboBoxItem(string text, string val)
        {
            Text = text;
            Value = val;
        }
    }
}
