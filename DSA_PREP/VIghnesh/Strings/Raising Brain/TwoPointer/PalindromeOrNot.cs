
namespace DSA_PREP.VIghnesh.Strings.TwoPointer;

public class PalindromeOrNot
{

    public static bool StirngPalindromeOrNot(string str)
    {
        int i = 0;
        int j = str.Length-1;

        str = str.ToLower();

        while (i < j)
        {
            if (!char.IsLetterOrDigit(str[i]))
            {
                i++;continue;
            }
            if (!char.IsLetterOrDigit(str[j]))
            {
                j--; continue;
            }
            if (str[i] != str[j])
            {
                return false;
            }

            i++;
            j--;

        }
        return true;
    }
}
