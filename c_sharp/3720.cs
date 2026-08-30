using System.Text;

public class Solution
{
    public string LexGreaterPermutation(string s, string target)
    {
        int[] cnts = new int[26];
        for (int i = 0; i < s.Length; i++)
        {
            cnts[s[i] - 'a']++;
            cnts[target[i] - 'a']--;
        }

        char[] t = target.ToCharArray();
        for (int i = s.Length - 1; i >= 0; i--)
        {
            int c = t[i] - 'a';
            cnts[c]++;

            if (WithNegative(cnts)) continue;

            for (int j = c + 1; j < 26; j++)
            {
                if (cnts[j] > 0)
                {
                    cnts[j]--;
                    t[i] = (char)('a' + j);
                    return new string(t, 0, i + 1) + GetMinString(cnts);
                }
            }
        }
        return "";
    }

    private bool WithNegative(int[] cnts)
    {
        foreach (var cnt in cnts)
        {
            if (cnt < 0) return true;
        }

        return false;
    }

    private string GetMinString(int[] cnts)
    {
        StringBuilder sb = new();
        for (int i = 0; i < cnts.Length; i++)
        {
            sb.Append((char)('a' + i), cnts[i]);
        }

        return sb.ToString();
    }
}