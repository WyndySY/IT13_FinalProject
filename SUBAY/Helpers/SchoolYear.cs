using System;
using System.Collections.Generic;

namespace SUBAY.Helpers
{
    public static class SchoolYear
    {
        public const int StartMonth = 6;

        public static string Current()
        {
            DateTime today = DateTime.Today;
            int startYear = today.Month >= StartMonth ? today.Year : today.Year - 1;
            return Format(startYear);
        }

        public static List<string> Choices()
        {
            int currentStart = int.Parse(Current().Substring(0, 4));
            List<string> list = new List<string>();
            for (int y = currentStart - 2; y <= currentStart + 2; y++)
                list.Add(Format(y));
            return list;
        }

        private static string Format(int startYear)
        {
            return startYear + "-" + (startYear + 1);
        }
    }
}
