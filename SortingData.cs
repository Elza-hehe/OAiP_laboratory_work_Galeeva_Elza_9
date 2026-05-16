using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Laba_9_Sorting
{
    public static class SortingData
    {
        public static int comparison = 0;
        public static int permutation = 0;
        public static string time = "";

        public static void AddItems(RichTextBox rtb, int first = -1, int second = -1)
        {
            if (Context.Array == null) return;
            string line = "";
            foreach (var item in Context.Array)
            {
                if (item == first || item == second)
                    line += '[' + item.ToString() + ']' + " ";
                else
                    line += item.ToString() + " ";
            }
            rtb.AppendText(line.Trim() + "\n");
        }
    }
}
