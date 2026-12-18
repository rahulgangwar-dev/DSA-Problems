using System;
using System.Collections.Generic;
using System.Linq;

namespace DSA.Stack4
{
    public class DailyTemperature
    {
        public int[] DailyTemperatures(int[] temperatures)
        {
            Stack<int> stk = new Stack<int>();

            int[] answer = new int[temperatures.Length];

            for (int i = 0; i < temperatures.Length; i++)
            {

                while (stk.Count > 0 && temperatures[stk.Peek()] < temperatures[i])
                {
                    int val = stk.Pop();
                    int t = i - val;
                    answer[val] = t;
                }
                stk.Push(i);
            }
            while (stk.Count > 0)
            {
                answer[stk.Pop()] = 0;
            }
            return answer;
        }
    }
}
