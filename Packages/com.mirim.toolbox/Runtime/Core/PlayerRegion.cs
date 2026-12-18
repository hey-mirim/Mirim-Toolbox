using System;
using System.Globalization;
using UnityEngine;

namespace Mirim.Toolbox.Core
{
    public static class PlayerRegion
    {
        public const string UNKNOWN = "";

        private const int k_minutesPerHour = 60;

        public static string GetLocalRegionCode()
        {
            int l_offsetMinutes = (int)TimeZoneInfo.Local.BaseUtcOffset.TotalMinutes;
            string l_country = GetCountryCode();

            return $"{l_country}:{l_offsetMinutes}";
        }

        public static bool AreSameCountry(string p_regionA, string p_regionB)
        {
            if (!TryParse(p_regionA, out string l_countryA, out int _)) return false;
            if (!TryParse(p_regionB, out string l_countryB, out int _)) return false;

            return l_countryA == l_countryB;
        }

        public static float GetHourDistance(string p_regionA, string p_regionB)
        {
            if (!TryParse(p_regionA, out string _, out int l_offsetA)) return -1f;
            if (!TryParse(p_regionB, out string _, out int l_offsetB)) return -1f;

            return Mathf.Abs(l_offsetA - l_offsetB) / (float)k_minutesPerHour;
        }

        private static bool TryParse(string p_region, out string o_country, out int o_offsetMinutes)
        {
            o_country = string.Empty;
            o_offsetMinutes = 0;

            if (string.IsNullOrEmpty(p_region)) return false;

            string[] l_parts = p_region.Split(':');
            if (l_parts.Length != 2) return false;

            o_country = l_parts[0];
            return int.TryParse(l_parts[1], out o_offsetMinutes);
        }

        private static string GetCountryCode()
        {
            try
            {
                return RegionInfo.CurrentRegion.TwoLetterISORegionName;
            }
            catch (Exception)
            {
                return "ZZ";
            }
        }
    }
}
