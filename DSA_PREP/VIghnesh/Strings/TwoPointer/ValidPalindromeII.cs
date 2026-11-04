
namespace DSA_PREP.VIghnesh.Strings.TwoPointer;

public class ValidPalindromeII
{

    public static bool ValidPalindromesII(string str)
    {
        int l = 0;
        int r = str.Length - 1;

        while (l < r)
        {
            if (str[l] == str[r])
            {
                l++;
                r--;
            }
            
              return  IsPali(str, l + 1,r) || IsPali(str,l,r-1);
            
        }
        return true;
    }

    public static bool IsPali(string str,int l,int r)
    {
        while (l < r)
        {
            if (str[l] != str[r])
            {
                return false;
            }
            l++;r--;
        }
        return true;
    }
}
