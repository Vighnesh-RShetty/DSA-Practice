using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DSA_PREP.VIghnesh.Strings.Raising_Brain.Sliding_Window;

public class Optimized_Find_All_Anagram_In_String
{

    public static List<int> FindAllSubString_Optim(string s, string p)
    {
      
        //eg : cbaebabacd , abc
        int count = p.Length;
        int left = 0;

        List<int> res = new();

        Dictionary<char, int> pMap = new();
        Dictionary<char, int> sMap = new();

        for(int i = 0; i < p.Length; i++)
        {
            if (pMap.ContainsKey(p[i]))
            {
                pMap[p[i]]++;
            }
            else
            {
                pMap.Add(p[i], 1);
            }
        }

        for (int right = 0; right < s.Length; right++)
        {
            if (sMap.ContainsKey(s[right]))
            {
                sMap[s[right]]++;
            }
            else
            {
                sMap.Add(s[right], 1);
            }

            if (pMap.ContainsKey(s[right])  && sMap[s[right]] <= pMap[s[right]])
            {
                count--;
            }

            if (right - left + 1 > p.Length)

            {
                sMap[s[left]]--;
                if (pMap.ContainsKey(s[left]) && (sMap[s[left]] < pMap[s[left]]))
                    {

                    count++;
                }

                left++; 
                
            }

            if (count == 0)
            {
                res.Add(left);
            }

        }

        return res;
       

    }

}