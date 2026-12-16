using System;
using System.Collections.Generic;
using System.Linq;

namespace DSA.Array1
{
    internal class CheckifArrayIsSortedandRotated
    {
        //Input: nums = [3, 4, 5, 1, 2]
        //Output: true
        public int IsSortedandRotated(int[] nums)
        {
            int rotateCount = 0;
            int startVal = nums[0];

            for (int i = 1; i < nums.Length; i++)
            {
                if (nums[i - 1] > nums[i])
                {
                    rotateCount++;
                }
            }

            return rotateCount;
        }
    }
}
