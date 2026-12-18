using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DSA.Stack4
{
    internal class ValidParentheses
    {
        public static bool IsValid(string s)
        {
            //string s = "(]";
            //bool Valid = ValidParentheses.IsValid(s);

            //Console.WriteLine("Valid String: " + Valid);
            Stack<char> chars = new Stack<char>();
            for (int i=0;i<s.Length;i++)
            {
                if (s[i] == '(' || s[i] == '{' || s[i] == '[')
                {
                    chars.Push(s[i]);
                }
                else
                {
                    if(chars.Count == 0)
                    {
                        return false;
                    }
                    if((chars.Peek() == '(' && s[i] == ')') 
                        || (chars.Peek() == '{' && s[i] == '}') || (chars.Peek() == '[' && s[i] == ']'))
                    {
                        chars.Pop();
                    }
                    else
                    {
                        return false;
                    }
                }
            }

            return true;
        }
    }
}
