using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StaticStringBuilderExtensions.Models
{
    public static  class Helper
    {
        public static bool IsOdd( this int eded)
        {
            if (eded % 2 == 1)
            {
                return true;
            }
            return false;
        }
        public static bool IsEven(this int eded)
        {
            if (eded %2 == 0)
            {
                return true;
            }
            return false;
        }
        public static bool HasDigit( this string str)
        {
           foreach(char c in str)
            {
                if (char.IsDigit(c))
                    return true;
            }
            return false;
        }
        public static bool CheckPassword(this string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                return false;
            }
            if (password.Length < 8)
            {
                return false;
            }
            bool upper = false;
            bool lower = false;
            bool digit = false;
           foreach(char c in password)
            {
                if (char.IsDigit(c))
                {
                    digit = true;
                }
                if (char.IsUpper(c))
                {
                    upper =  true;
                }
                if (char.IsLower(c))
                {
                    lower =  true;
                }
                if (upper && lower && digit)
                {
                    return true;
                }
                
            }
            return false;
        }
        public static string Capitalize(this string cap)
        {
            if (string.IsNullOrEmpty(cap))
            {
                return cap;
            }
            return char.ToUpper(cap[0]) + cap.Substring(1).ToLower();
        }
        public static string CustomSubstring(this string text,int startindex)
        {
     
            string str = "";
            for (int i = startindex; i < text.Length; i++) 
            {
                str += text[i];
            }
            return str;
        }
        public static bool CustomContains(this string text, string target)
        {
            for (int i = 0; i <= text.Length - target.Length; i++)
            {
                int j;
                for (j = 0; j < target.Length; j++)
                {
                    if (text[i + j] != target[j])
                        break;
                }
                if (j == target.Length)
                    return true;
            }
            return false;
        }

    }
}
