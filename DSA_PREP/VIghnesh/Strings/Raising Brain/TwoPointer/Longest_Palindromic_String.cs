using System.Globalization;
using System.Security;

namespace DSA_PREP.VIghnesh.Strings.TwoPointer;

public class Longest_Palindromic_String
{
    public static string PalindormeStrig(string str)
    {

        string res = "";

        for(int i = 0; i < str.Length; i++)
        {
            for(int j = i; j < str.Length; j++)
            {
                if (IsPalindrom(str, i, j))
                {
                    if(j-i+1 > res.Length)
                    {
                        res = str.Substring(i, j + 1);
                    }
                }
            }
        }
        return res;
    }

    public static bool IsPalindrom(string str,int left,int right)
    {
        while (left < right)
        {
            if (str[left] != str[right])
            {
                return false;
            }
            left++;right--;

        }
        return true;
    }

    public static string OptimisedStringQUestion(string str)
    {
        int start = 0;
        int maxLength = 1;
        for(int i = 0; i < str.Length; i++)
        {
            int odd = CheckAndReturnLength(str, i, i);
            int even = CheckAndReturnLength(str, i, i + 1);


            int currentLength = Math.Max(odd, even);

            if(currentLength > maxLength)
            {
                maxLength = currentLength;
                start = i - (currentLength - 1) / 2;

            }
        }
        return str.Substring(start, maxLength);
    }

    public static int CheckAndReturnLength(string str,int l,int r)
    {
        while (l >= 0 && r < str.Length&&l<r)
        {
            if (str[l] == str[r])
            {
                l--;r++;
            }
        }
        return r - l -1;
    }
}
