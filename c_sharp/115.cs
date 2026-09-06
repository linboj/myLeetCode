public class Solution
{
    public int NumDistinct(string s, string t)
    {
        int n = s.Length, m = t.Length;
        if (m > n) return 0;

        int[] dp = new int[m + 1];
        dp[m] = 1;

        for (int i = n - 1; i >= 0; i--)
        {
            char sc = s[i];
            for (int j = 0; j < m; j++)
            {
                char tc = t[j];
                if (sc == tc)
                {
                    dp[j] = dp[j + 1] + dp[j];
                }
            }
        }
        return dp[0];
    }
}