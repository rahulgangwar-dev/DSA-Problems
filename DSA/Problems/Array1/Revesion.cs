using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DSA.Array
{
    internal class Array1
    {

        //Problem 19. Valid Anagram
        //public static bool LongestSubstring(string str1,string str2)
        //{
        //    if(str1.Length != str2.Length)
        //    {
        //        return false;
        //    }
        //    Dictionary<char, int> dic = new Dictionary<char, int>();
        //    for(int i = 0; i < str1.Length; i++)
        //    {
        //        if (dic.ContainsKey(str1[i]))
        //        {
        //            dic[str1[i]]++;
        //        }
        //        else
        //        {
        //            dic[str1[i]] = 1;
        //        }
        //    }
        //    for(int i = 0; i < str2.Length; i++)
        //    {
        //        if (dic.ContainsKey(str2[i]))
        //        {
        //            dic[str2[i]]--;
        //        }
        //        if (dic[str2[i]] == 0)
        //        {
        //            return false;
        //        }
        //    }
        //}

        //Problem 18. Longest Substring Without Repeating Characters
        public static int LongestSubstring(string str)
        {
            int maxCount = 0;
            int count = 0;
            HashSet<char> chars = new HashSet<char>();
            for(int i = 0; i < str.Length; i++)
            {
                while (chars.Contains(str[i]))
                {
                    chars.Remove(str[i]);
                    count--;
                }
                if (!chars.Contains(str[i]))
                {
                    chars.Add(str[i]);
                    count++;
                }
                maxCount = Math.Max(count,maxCount);
            }
            return maxCount;
        }

        //Problem 17. Longest Subarray With Sum K
        public static int[] LongestSubArray(int k,int[] arr)
        {
            k = arr.Length % k;
            int max = 0;
            int tempSum = 0;
            int start = 0;int end = 0;
            for(int i = 0; i < arr.Length; i++)
            {
                tempSum += arr[i];
                if(tempSum == k)
                {
                    end = i;
                    max = Math.Max(max, end - start);
                }
                while (tempSum>k)
                {
                    tempSum = tempSum - arr[start];
                    start++;
                }
            }

            return new int[] {start,end};
        }

        //Problem 16. Maximum Consecutive Ones
        public static int ConsecutiveOnes(int[] arr)
        {
            int max = 0;
            int tempSum = 0;
            for(int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == 1)
                {
                    tempSum++;
                }
                else
                {
                    max = Math.Max(max,tempSum);
                    tempSum = 0;
                }
            }

            return max;
        }

        //Problem 15. Product of Array Except Self

        //1,2,3,4,5
        public static int[] ProductOfSum(int[] arr)
        {
            int start = 0;
            int end = arr.Length-1;
            int[] prefix = new int[arr.Length];
            int[] suffix = new int[arr.Length];

            for(int i = 0; i < arr.Length; i++)
            {
                if (start == 0)
                {
                    arr[i] = 1;
                }
                if(end == 0)
                {
                    arr[arr.Length-1-i] = 1;
                }
                prefix[start] *= arr[start - 1];
                suffix[end] *= arr[end + 1];
                start++;
                end++;
            }
            for(int i = 0; i < arr.Length; i++)
            {
                arr[i] = prefix[i] * suffix[i];
            }


            return arr;
        }

        //Problem 14. Merge Two Sorted Arrays
        public static int[] Merge(int[] arr1,int[] arr2)
        {
            int index1 = 0;
            int index2 = 0;
            int[] arr = new int[arr1.Length+arr2.Length];
            int i = 0;
            while ((arr1.Length + arr2.Length) > i)
            {
                if (arr1[index1] > arr2[index2])
                {
                    arr[i] = arr1[index1];
                    index1++;
                }
                else
                {
                    arr[i] = arr2[index2];
                    index2++;
                }
                i++;
            }

            return arr;
        }

        //Problem 13. Two Sum
        public static int[] TwoSum(int sum,int[] arr)
        {
            Dictionary<int, int> dic = new Dictionary<int, int>();
            for(int i = 0; i < arr.Length; i++)
            {
                int needed = sum - arr[i];
                if (dic.ContainsKey(needed))
                {
                    return new int[] { i, dic[needed] };
                }
                if (!dic.ContainsKey(arr[i]))
                {
                    dic[arr[i]] = i;
                }
            }

            return new int[] {-1,-1};
        }

        //Problem 12. Majority Element
        public static int MajorityElement(int[] arr)
        {
            Dictionary<int, int> dic = new Dictionary<int, int>();
            for(int i = 0; i < arr.Length; i++)
            {
                if (dic.ContainsKey(arr[i]))
                {
                    arr[i]++;
                }
                else
                {
                    arr[i] = 1;
                }
            }

            return dic.Max(d => d.Value);
        }

        //Problem 11. Best Time To Buy And Sell Stock
        public static int BestTime(int[] arr)
        {
            int maxProfit = 0;
            int currentProf = 0;
            int buy = arr[0];
            for(int i = 1; i < arr.Length; i++)
            {
                if (arr[i] < buy)
                {
                    buy = arr[i];
                }
                else
                {
                    currentProf = arr[i] - buy;
                }
                maxProfit = Math.Max(currentProf, maxProfit);
            }

            return maxProfit;
        }

        //Problem 10. Maximum Subarray Sum (Kadane)
        //public static int MaximumSubarray(int[] arr)
        //{
        //    int maximum = arr[0];
        //    int tempSum = arr[0];
        //    for(int i = 1; i < arr.Length; i++)
        //    {
        //        //tempSum = tempSum + arr[i];
        //        //if (tempSum < 0)
        //        //{
        //        //    tempSum = 0;
        //        //}
        //        currentSum = Math.Max(arr[i], currentSum + arr[i]);
        //        maximum = Math.Max(maximum, tempSum);
        //    }

        //    return maximum;
        //}

        //Problem 9. Find Missing Number
        public static int MissingNumber(int start, int[] arr)
        {
            int sum = 0;
            int expected = 0;
            for(int i = 0; i < arr.Length; i++)
            {
                sum += arr[i];
                expected += start;
                start++;
            }
            expected += start;
            return expected - sum;
        }

        //Problem 8. Left Rotate Array by k
        public static int[] LeftRotatek(int k,int[] arr)
        {
            k = k % arr.Length;
            int index = 0;
            for (int r = 0; r < k; r++)
            {
                int first = arr[0];

                for (int i = 0; i < arr.Length - 1; i++)
                {
                    arr[i] = arr[i + 1];
                }

                arr[arr.Length - 1] = first;
            }
            return arr;
        }

        //Problem 7. Left Rotate Array by 1
        public static int[] LeftRotate(int[] arr)
        {
            int first = arr[0];

            for (int i = 0; i < arr.Length - 1; i++)
            {
                arr[i] = arr[i + 1];
            }

            arr[arr.Length - 1] = first;

            return arr;
        }

        //Problem 6. Move Zeroes To End
        public static int[] MoveZeros(int[] arr)
        {
            int index = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] ==0)
                {
                    if(index == 0)
                        index = i;
                }
                {
                    arr[index] = arr[i];
                    index++;
                }
            }
            return arr;
        }

        //Problem 5. Remove Duplicates from Sorted Array
        public static int[] RemoveDuplicate(int[] arr)
        {
            if (arr.Length == 0)
            {
                return new int[0];
            }

            int index = 1;

            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i] != arr[i - 1])
                {
                    arr[index] = arr[i];
                    index++;
                }
            }

            int[] ans = new int[index];

            for (int i = 0; i < index; i++)
            {
                ans[i] = arr[i];
            }

            return ans;
        }

        //Problem 4. Check if Array is Sorted
        public static bool CheckSortedArray(int[] arr)
        {
            bool increase = arr[0] > arr[1] ? false : true;
            for (int i = 0; i < arr.Length-1; i++)
            {
                if (increase && arr[i] > arr[i + 1])
                {
                    return false;
                }
                if(!increase && arr[i] < arr[i + 1])
                {
                    return false;
                }
            }
            return true;
        }

        //Problem 3. Reverse Array
        public static int[] ReverseArray(int[] arr)
        {
            if (arr.Length == 0)
            {
                return new int[0];
            }
            int start = 0;
            int end = arr.Length-1;

            while (start < end)
            {
                int temp = arr[start];
                arr[start] = arr[end];
                arr[end] = temp;
                start++;
                end--;
            }
            return arr;
        }



        //Problem 2: Find Second Largest Element
        public static int SecondLargestElemnt(int[] arr)
        {
            int max = int.MinValue;
            int second = int.MinValue;
            for (int i = 1; i < arr.Length; i++)
            {
                if(arr[i] > max)
                {
                    second = max;
                    max = arr[i];
                }
                else if (arr[i] > second && arr[i] != max)
                {
                    second = arr[i];
                }
            }
            return second;
        }


        //Problem 1: Find Maximum Element in Array
        public static int MaxElemnt(int[] arr)
        {
            if(arr.Length == 0)
            {
                return 0;
            }
            int max = arr[0];
            for(int i = 1; i < arr.Length; i++)
            {
                max = Math.Max(max, arr[i]);
            }
            return max;
        }

    }
}

