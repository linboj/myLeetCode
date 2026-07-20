using System.Text;

public class Solution
{
    public string SmallestSubsequence(string s)
    {
        int[] cnts = new int[26];
        foreach (var c in s)
        {
            cnts[c - 'a']++;
        }
        int used = 0;
        StringBuilder sb = new();

        foreach (var c in s)
        {
            int idx = c - 'a';
            if ((used & (1 << idx)) == 0)
            {
                while (sb.Length > 0 && sb[^1] > c)
                {
                    if (cnts[sb[^1] - 'a'] > 0)
                    {
                        used -= 1 << (sb[^1] - 'a');
                        sb.Length--;
                    }
                    else
                    {
                        break;
                    }
                }
                used |= 1 << idx;
                sb.Append(c);
            }
            cnts[idx]--;
        }
        return sb.ToString();
    }
}