using System.Globalization;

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
}
