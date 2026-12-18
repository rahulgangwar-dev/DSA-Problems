using System;
using System.Buffers;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DSA.Testing
{
    internal class Pattern
    {
        //int[] nums = [1, 2, 3, 4, 5, 6, 7, 8, 9, 0];

        //Pattern.Pattern1(nums);
        public static void Pattern1(int[] arr)
        {
            int k = 1;
            int j = 0;
            for(int i = 0; i < arr.Length; i++)
            {
                if (k == j)
                {
                    Console.WriteLine();
                    j = 0;
                    k++;
                }
                Console.Write(arr[i]+" ");
                j++;
            }
        }

        //int[] nums = [0, -1, 2, -3, 1];
        //int target = -2;

        //bool ans = Pattern.remo(nums, target);
        //Console.Write("Pair Exists: " + ans);

        public static bool FindPair(int[] arr,int target)
        {
            for(int i = 0; i < arr.Length; i++)
            {
                for(int j = 0; j < arr.Length; j++)
                {
                    if (arr[i] + arr[j] == target)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public static bool FindPair1(int[] arr,int target)
        {
            Dictionary<int, int> dic = new Dictionary<int, int>();
            for(int i = 0; i < arr.Length; i++)
            {
                int needed = target - arr[i];
                if (dic.ContainsKey(needed))
                {
                    return true;
                }
                if (!dic.ContainsKey(arr[i]))
                {
                    dic[arr[i]] = arr[i];
                }
            }
            return false;
        }

        //abcd**dcf*ee*
        //abdce

        //string s = "abcd**dcf*ee*";

        //string ans = Pattern.RemoveAdjacent2(s);
        //Console.Write("New String " + ans);
        public static string RemoveAdjacent(string s)
        {
            char[] ch = s.ToCharArray();
            int i = 0;
            int count = 0;
            while (i < ch.Length || count!=0)
            {
                if (ch.Length == i)
                {
                    i--;
                }
                if (count != 0 && ch[i] != '*')
                {
                    int newI = count*2;
                    while (newI != 0)
                    {
                        ch[i] = '0';
                        newI--;
                        i--;
                        count = 0;
                    }
                }
                if (ch[i] == '*')
                {
                    count++;
                }
                i++;
            }
            string t = "";
            for(int j = 0; j < ch.Length; j++)
            {
                if (ch[j] != '0')
                {
                    t += ch[j];
                }
            }
            return t;
        }
        public static string RemoveAdjacent1(string s)
        {
            Stack<char> stack = new Stack<char>();

            foreach (char ch in s)
            {
                if (ch == '*')
                {
                    if (stack.Count > 0)
                    {
                        stack.Pop();
                    }
                }
                else
                {
                    stack.Push(ch);
                }
            }

            char[] result = stack.Reverse().ToArray();
            return new string(result);
        }
        public static string RemoveAdjacent2(string s)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char ch in s)
            {
                if (ch == '*')
                {
                    if(sb.Length > 0)
                    {
                        sb.Length--;
                    }
                }
                else
                {
                    sb.Append(ch);
                }
            }
            return sb.ToString();
        }



    }
}
