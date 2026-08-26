public class Solution
{
    public string ShortestBeautifulSubstring(string s, int k)
    {
        List<int> ones = new();
        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];
            if (c == '1')
                ones.Add(i);
        }
        int n = ones.Count;
        if (ones.Count < k) return "";

        int lIdx = 0, rIdx = k - 1;
        string ans = s.Substring(ones[lIdx], ones[rIdx++] - ones[lIdx++] + 1);
        while (rIdx < n)
        {
            var cur = s.Substring(ones[lIdx], ones[rIdx++] - ones[lIdx++] + 1);
            if (cur.Length < ans.Length || (cur.Length == ans.Length && string.CompareOrdinal(cur, ans) < 0))
                ans = cur;
        }

        return ans;
    }
}