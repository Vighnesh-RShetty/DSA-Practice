
namespace DSA_PREP.VIghnesh.Strings.TwoPointer;

public class ReverseString
{
    public static void ReverseStr(char[] str)
    {

        int i = 0;
        int j = str.Length - 1;

        while (i < j)
        {
            char temp = str[i];
            str[i] = str[j];
            str[j] = temp;
            i++;
            j--;
        }
    }
}
