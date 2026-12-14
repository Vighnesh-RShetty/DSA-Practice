

namespace DSA_PREP.VIghnesh.Strings.Raising_Brain.Sliding_Window;

public class Longest_Substring_With_K_Unique
{

    public static int Brute_Longest_Substring_With_K_Unique(string str,int k)
    {

        //aabacbebebe
        int maxLength = 0;
        for(int i = 0; i < str.Length; i++)
        {
            HashSet<char> set = new();
            for (int j = i; j < str.Length; j++)
            {
               set.Add(str[j]);
                if (set.Count == k && (j-i+1) > maxLength)
                {
                    maxLength = j-i+1;
                } else if (set.Count > k)
                {
                    break;
                }
            }
            
        }
        return maxLength;
    }

    public static int Optimal_Longest_Substring_With_K_Unique(string str, int k)
    {
        int maxLength;
        int l = 0;

        Dictionary<char, int> subStringMap = new();

        for(int right = 0; right < str.Length; right++)
        {
            if (!subStringMap.ContainsKey(str[right]))
            {
                subStringMap.Add(str[right],1);
            }
        }
           
    }
}
