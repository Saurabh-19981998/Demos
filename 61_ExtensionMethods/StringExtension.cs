using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _61_ExtensionMethods
{
    public static class StringExtension
    {
        public class OldMethod
        {
            public void method()
            {
                string s = "capital";
                s = s.ToUpper();
                
            }
            
        }
        public static string ToUpper(this string input)
        {
            if(string.IsNullOrWhiteSpace(input))
            {
                return string.Empty;
            }

            char[] a= input.ToCharArray();
            a[0] = char.ToUpper(a[0]);
            return new string(a);
        }
    }
}
