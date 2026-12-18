using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DSA.Stack4
{
    

    public class MinStack
    {
        //    private Stack<long> stack;
        //    private long minValue;

        //    public MinStack()
        //    {
        //        stack = new Stack<long>();
        //    }

        //    //[-2,0,-3]
        //    public void Push(int val)
        //    {
        //        if (stack.Count == 0)
        //        {
        //            stack.Push(val);
        //            minValue = val;
        //        }
        //        else if (val >= minValue)
        //        {
        //            stack.Push(val);
        //        }
        //        else
        //        {
        //            long encoded = 2L * val - minValue;

        //            stack.Push(encoded);

        //            minValue = val;
        //        }
        //    }

        //    public void Pop()
        //    {
        //        stack.Pop();
        //    }

        //    public int Top()
        //    {
        //        return stack.Peek().value;
        //    }

        //    public int GetMin()
        //    {
        //        return stack.Peek().minValue;
        //    }
    }
    public class MinStack1
    {
        private Stack<(int value, int minValue)> stack;

        public MinStack1()
        {
            stack = new Stack<(int, int)>();
        }

        public void Push(int val)
        {
            if (stack.Count == 0)
            {
                stack.Push((val, val));
            }
            else
            {
                int currentMin = Math.Min(val, stack.Peek().minValue);
                stack.Push((val, currentMin));
            }
        }

        public void Pop()
        {
            stack.Pop();
        }

        public int Top()
        {
            return stack.Peek().value;
        }

        public int GetMin()
        {
            return stack.Peek().minValue;
        }
    }
}

    /**
     * Your MinStack object will be instantiated and called as such:
     * MinStack obj = new MinStack();
     * obj.Push(val);
     * obj.Pop();
     * int param_3 = obj.Top();
     * int param_4 = obj.GetMin();
     */
