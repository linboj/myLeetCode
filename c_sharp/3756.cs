public class Solution
{
    private static readonly long MOD = 1_000_000_007;
    private static readonly int MAX_N = 100_001;
    private static readonly long[] pow10 = new long[MAX_N];

    static Solution()
    {
        pow10[0] = 1;
        for (int i = 1; i < MAX_N; i++)
        {
            pow10[i] = pow10[i - 1] * 10 % MOD;
        }
    }

    public int[] SumAndMultiply(string s, int[][] queries)
    {
        int n = s.Length;
        int[] sum = new int[n + 1];
        int[] cnt = new int[n + 1];
        long[] x = new long[n + 1];

        for (int i = 0; i < n; i++)
        {
            int d = s[i] - '0';
            sum[i + 1] = sum[i] + d;
            cnt[i + 1] = cnt[i] + (d > 0 ? 1 : 0);
            x[i + 1] = d > 0 ? (x[i] * 10 + d) % MOD : x[i];
        }

        int m = queries.Length;
        int[] ans = new int[m];

        for (int i = 0; i < m; i++)
        {
            var l = queries[i][0];
            var r = queries[i][1] + 1;
            int length = cnt[r] - cnt[l];
            long val = (x[r] - x[l] * pow10[length] % MOD + MOD) % MOD;
            long curSum = sum[r] - sum[l];
            ans[i] = (int)(val * curSum % MOD);
        }

        return ans;
    }
}