public class Solution
{
    public int MinChanges(string s)
    {
        int n = s.Length;
        int ans = 0;

        for (int i = 0; i < n; i += 2)
        {
            ans += Math.Abs(s[i] - s[i + 1]);
        }

        return ans;
    }
}