public class Solution
{
    private const int MOD = 1_000_000_007;
    public int DistinctSubseqII(string s)
    {
        int n = s.Length;
        int[] dp = new int[n + 1];
        dp[0] = 1;

        int[] last = new int[26];
        Array.Fill(last, -1);

        for (int i = 0; i < n; i++)
        {
            int idx = s[i] - 'a';
            dp[i + 1] = dp[i] * 2 % MOD;

            if (last[idx] != -1)
                dp[i + 1] -= dp[last[idx]];

            dp[i + 1] %= MOD;
            last[idx] = i;
        }

        dp[n]--;
        if (dp[n] < 0) dp[n] += MOD;

        return dp[n];
    }
}