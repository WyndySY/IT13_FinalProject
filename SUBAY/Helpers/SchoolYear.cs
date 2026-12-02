using System;
using System.Collections.Generic;

namespace SUBAY.Helpers
{
    /// <summary>
    /// Helpers for school years written like "2026-2027".
    /// Used by Sections now, and Enrollment later.
    /// </summary>
    public static class SchoolYear
    {
        /// <summary>
        /// The school year we are in today.
        /// Assumption: a school year starts in JUNE.
        ///   Dec 2026 -> "2026-2027"     Mar 2027 -> "2026-2027"     Jul 2027 -> "2027-2028"
        /// Change StartMonth if your school starts in another month (e.g. 8 for August).
        /// </summary>
        public const int StartMonth = 6;

        public static string Current()
        {
            DateTime today = DateTime.Today;
            int startYear = today.Month >= StartMonth ? today.Year : today.Year - 1;
            return Format(startYear);
        }

        /// <summary>A short list for dropdowns: 2 years back to 2 years ahead.</summary>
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
