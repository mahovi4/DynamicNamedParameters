using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedExpressions
{
    internal static class BoolExpressions
    {
        public static string BoolToString(this bool b)
        {
            return b ? "да" : "нет";
        }

        public static bool BoolFromString(this string s)
        {
            return s.Equals("да");
        }
    }
}
