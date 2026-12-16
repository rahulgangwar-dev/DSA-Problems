using System;
using System.Collections.Generic;
using System.Linq;

namespace DSA.Array1
{
    internal class MajorityElement
    {
        //Input: nums = [3,2,3]
        //Output: 3
        public int Element(int[] nums)
        {
            Array.Sort(nums);
            return nums[nums.Length / 2];
        }
    }
}
