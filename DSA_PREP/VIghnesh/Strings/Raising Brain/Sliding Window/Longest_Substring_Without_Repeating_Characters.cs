
namespace DSA_PREP.VIghnesh.Strings.Raising_Brain.Sliding_Window;

public class Longest_Substring_Without_Repeating_Characters
{
    public static int LongestSubstringWithoutRepeatingChar_Brute(string str)
    {
        int maxLength = 0;
        for(int i = 0; i < str.Length; i++)
        { 
            HashSet<char> charSet = new();
            for(int j = i; j < str.Length; j++)
            {
                if (!charSet.Contains(str[j]))
                {
                    charSet.Add(str[j]);
                    maxLength = Math.Max(maxLength, j-i+1);
                }
                else { 
                    break;

                }
            }
        }
        return maxLength;
    }

    public static int LongestSubstringWithoutRepeatingChar_Optimal(string str)
    {
        int maxLength = 0;
        int left = 0;
        Dictionary<char, int> stringDictionary = new();

        for (int right = 0; right < str.Length; right++)
        {
            if (!stringDictionary.ContainsKey(str[right]))
            {
                stringDictionary.Add(str[right], 1);
            }
            else
            {
                stringDictionary[str[right]]++;
            }

            while (stringDictionary[str[right]]>1)
            {
                stringDictionary[str[left]]--;
                left++;
            }
            maxLength = Math.Max(maxLength, right-left+1);
        }
        return maxLength;
    }

    public static int LongestSubstringWithoutRepeatingChar_Optimal_2(string str)
    {
        int maxLength = 0;
        int left = 0;
        Dictionary<char, int> stringDictionary = new();

        for (int right = 0; right < str.Length; right++)
        {
            if (!stringDictionary.ContainsKey(str[right]))
            {
                stringDictionary.Add(str[right], right);
                maxLength = Math.Max(maxLength,(right-left)+1);

            }
            else
            {
                left = Math.Max(left, stringDictionary[str[right]]+1);
            }

           
            maxLength = Math.Max(maxLength, right - left + 1);
        }
        return maxLength;
    }
}
