using System;
using System.Collections.Generic;
using System.Linq;

namespace DSA.Stack4
{
    public class EvaluateReversePolishNotation
    {
        public int EvalRPN(string[] tokens)
        {
            Stack<int> stk = new Stack<int>();
            for (int i = 0; i < tokens.Length; i++)
            {
                if (tokens[i] == "+")
                {
                    int a = stk.Pop();
                    int b = stk.Pop();
                    stk.Push(a + b);
                }
                else if (tokens[i] == "-")
                {
                    int a = stk.Pop();
                    int b = stk.Pop();
                    stk.Push(b - a);
                }
                else if (tokens[i] == "*")
                {
                    int a = stk.Pop();
                    int b = stk.Pop();
                    stk.Push(a * b);
                }
                else if (tokens[i] == "/")
                {
                    int a = stk.Pop();
                    int b = stk.Pop();
                    stk.Push(b / a);
                }
                else
                {
                    stk.Push(int.Parse(tokens[i]));
                }
            }
            return stk.Count > 0 ? stk.Peek() : -1;

        }
    }
}
