public class Solution
{
    public int MaxActiveSectionsAfterTrade(string s)
    {
        int n = s.Length;
        int cnt1 = 0;
        foreach (var c in s)
        {
            cnt1 += c - '0';
        }

        int i = 0;
        int maxGain = 0;
        int prev = int.MinValue;
        int cur = 0;

        while (i < n)
        {
            int start = i;
            while (i < n && s[i] == s[start])
                i++;

            if (s[start] == '0')
            {
                cur = i - start;
                maxGain = Math.Max(maxGain, prev + cur);
                prev = cur;
            }
        }

        return cnt1 + maxGain;
    }
}