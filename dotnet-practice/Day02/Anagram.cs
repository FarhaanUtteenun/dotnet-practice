using System;
using System.Collections.Generic;
using System.Text;

namespace dotnet_practice.Day02
{
    public class Anagram
    {
        // anagrams are words with same characters in different order
        // e.g anagram and nagaram

        public bool AreAnagrams(string str1, string str2)
        {
            if (str1.Length != str2.Length)
            {
                return false;
            }

            var map = new Dictionary<char, int>();

            // Count characters in first string
            foreach (char c in str1)
            {
                if (map.ContainsKey(c))
                {
                    map[c]++;
                }
                else
                {
                    map[c] = 1;
                }
            }

            // Decrease count using second string
            foreach (char c in str2)
            {
                if (!map.ContainsKey(c))
                {
                    return false;
                }

                map[c]--;

                if (map[c] < 0)
                {
                    return false;
                }
            }

            return true;
        }

    }
}
