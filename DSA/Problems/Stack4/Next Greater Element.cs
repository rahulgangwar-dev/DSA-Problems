using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DSA.Stack4
{
    internal class FindNextGreaterElement
    {
        public static int[] NextGreaterElement(int[] nums1, int[] nums2)
        {
            int[] ans = new int[nums1.Length];

            for(int i = 0; i < nums1.Length; i++)
            {
                int index = -1;
                for(int j = 0; j < nums2.Length; j++)
                {
                    if (nums1[i] == nums2[j])
                    {
                        index = j;
                    }
                }

                int ansVal = -1;

                for(int j = index + 1; j < nums2.Length; j++)
                {
                    if (nums2[j] > nums1[i])
                    {
                        ansVal = nums2[j];
                        break;
                    }
                }
                ans[i] = ansVal;

            }
            return ans;
        }

        public int[] TwoSum(int[] nums, int target)
        {
            Dictionary<int, int> keyValues = new Dictionary<int, int>();
            for(int i = 0; i < nums.Length; i++)
            {
                int needed = target - nums[i];
                if (keyValues.ContainsKey(needed))
                {
                    return [i, keyValues[needed]];
                }
                else
                {
                    keyValues[nums[i]] = i;
                }
            }
            return [-1, -1];
        }

    }
}
