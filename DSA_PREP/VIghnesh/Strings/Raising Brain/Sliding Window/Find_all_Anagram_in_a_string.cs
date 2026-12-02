

namespace DSA_PREP.VIghnesh.Strings.Raising_Brain.Sliding_Window;

public class Find_all_Anagram_in_a_string
{
    public static List<int> Substrings(string s,string p)
    {
        List<int> listString = new();

        for(int i = 0;i<(s.Length - p.Length); i++)
        {
            string windowString = s.Substring(i, p.Length);

            if(CheckAnagram(windowString, p))
            {
                listString.Add(i);
            }
        }
        return listString;
    }
    public static bool CheckAnagram(string s,string p)
    {
        char[] pSorted = p.ToCharArray();
        Array.Sort(pSorted);

        char[] sSorted = s.ToCharArray();
        Array.Sort(sSorted);

        int i = 0;int j = 0;

        while (i < pSorted.Length && j < sSorted.Length)
        {

            if (pSorted[i] == sSorted[j])
            {
                i++; j++;
            }
            else
            {
                return false;
            }
        }
        return true;
    }
      
    public static List<int> Anagram_Brute_Force(string s,string p)
    {
        int n = s.Length;
        int k = p.Length;

        List<int> res = new();

        int[] pCount = new int[26];

        foreach(char c in  p.ToCharArray())
        {
            pCount[c - 'a']++;
        }

        for(int i = 0; i <= n-k; i++)
        {
            int[] sCount = new int[26];

            for(int j = i; j < i + k; j++)
            {
                sCount[s[j] - 'a']++;
            }
            if (pCount.SequenceEqual(sCount))
            {
                res.Add(i);
            }
           
        }
        return res;
    }
}
