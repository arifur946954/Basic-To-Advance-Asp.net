using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basic_To_Advance_Asp.net
{
    internal class Reverse_String
    {
        public void ReverseString()
        {
            String value = "hello world";
            String reverseValue = "";
            int len = value.Length - 1;
            for (int i = len; i >= 0; i--)
            {
                reverseValue = reverseValue + value[i];
            }
            Console.WriteLine("reverse string is " + reverseValue);


        }
    }
}
