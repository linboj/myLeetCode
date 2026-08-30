using System.Text;

public class Solution
{
    public string LexPalindromicPermutation(string s, string target)
    {
        int n = s.Length;

        if (n == 1)
        {
            return string.Compare(s, target) > 0 ? s : "";
        }

        int[] cnts = new int[26];
        foreach (var c in s)
        {
            cnts[c - 'a']++;
        }

        string oddChar = "";
        for (int i = 0; i < 26; i++)
        {
            if (cnts[i] % 2 == 1)
            {
                if (oddChar != "") return "";
                oddChar = ((char)(i + 'a')).ToString();
            }
            cnts[i] /= 2;
        }

        StringBuilder prefix = new();

        for (int i = 0; i < n / 2; i++)
        {
            bool found = false;

            for (int j = 0; j < 26; j++)
            {
                if (cnts[j] == 0) continue;

                cnts[j]--;
                if (Check(prefix.ToString(), (char)(j + 'a'), cnts, oddChar, target))
                {
                    prefix.Append((char)(j + 'a'));
                    found = true;
                    break;
                }
                else
                {
                    cnts[j]++;
                }
            }

            if (!found) return "";

            if (prefix[i] > target[i])
            {
                StringBuilder left = new StringBuilder(prefix.ToString());
                for (int j = 0; j < 26; j++)
                {
                    left.Append((char)(j + 'a'), cnts[j]);
                }

                char[] rightArr = left.ToString().ToCharArray();
                Array.Reverse(rightArr);
                string p = left.ToString() + oddChar + new string(rightArr);
                return p;
            }
        }

        char[] suffixArr = prefix.ToString().ToCharArray();
        Array.Reverse(suffixArr);
        return prefix.ToString() + oddChar + new string(suffixArr);
    }

    private bool Check(string prefix, char c, int[] cnts, string oddChar, string target)
    {
        StringBuilder left = new(prefix);
        left.Append(c);

        for (int i = 25; i >= 0; i--)
        {
            left.Append(new string((char)(i + 'a'), cnts[i]));
        }

        char[] rightArr = left.ToString().ToCharArray();
        Array.Reverse(rightArr);
        string p = left + oddChar + new string(rightArr);

        return string.Compare(p, target) > 0;
    }
}