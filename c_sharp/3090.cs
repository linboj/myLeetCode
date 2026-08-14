public class Solution
{
    public int MaximumLengthSubstring(string s)
    {
        int[] cnts = new int[26];
        int ans = 2;
        int l = 0;

        for (int r = 0; r < s.Length; r++)
        {
            char c = s[r];
            cnts[c - 'a']++;
            while (cnts[c - 'a'] > 2)
            {
                cnts[s[l++] - 'a']--;
            }

            ans = Math.Max(ans, r - l + 1);
        }

        return ans;
    }
}