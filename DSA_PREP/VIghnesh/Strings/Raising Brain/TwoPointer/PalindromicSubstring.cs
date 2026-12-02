
namespace DSA_PREP.VIghnesh.Strings.TwoPointer;

public class PalindromicSubstringString
{
    public static int OptimisedStringQuestion(string str)
    {
        int count = 0;

        for (int i = 0; i < str.Length; i++)
        {
            // Odd-length palindromes
            count += CountPalindromes(str, i, i);

            // Even-length palindromes
            count += CountPalindromes(str, i, i + 1);
        }

        return count;
    }

    public static int CountPalindromes(string str, int l, int r)
    {
        int count = 0;

        while (l >= 0 &&
               r < str.Length &&
               str[l] == str[r])
        {
            count++;

            l--;
            r++;
        }

        return count;
    }
}
