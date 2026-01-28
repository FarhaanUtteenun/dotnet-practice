using System;
using System.Collections.Generic;
using System.Text;

namespace dotnet_practice.Day01
{
    public class TwoSum
    {
        public int[] CalculateSum(int[] inputNums, int target)
        {
            var map = new Dictionary<int, int>();

            for (int i = 0; i < inputNums.Length; i++)
            {
               int complement = target - inputNums[i];

                if (map.TryGetValue(complement, out int index))
                {
                    return new[] { index, i };
                }

                map[inputNums[i]] = i;
            }
            return Array.Empty<int>();
        }
    }
}

