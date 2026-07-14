public class Solution
{
    private const int MOD = 1_000_000_007;
    public int SubsequencePairCount(int[] nums)
    {
        int m = 0;
        foreach (var num in nums)
        {
            m = Math.Max(m, num);
        }

        int[,] dp = new int[m + 1, m + 1];
        dp[0, 0] = 1;

        foreach (var num in nums)
        {
            int[,] nextDp = new int[m + 1, m + 1];
            for (int i = 0; i <= m; i++)
            {
                int divisor1 = GCD(i, num);
                for (int j = 0; j <= m; j++)
                {
                    int val = dp[i, j];
                    if (val == 0) continue;

                    int divisor2 = GCD(j, num);
                    nextDp[i, j] = (nextDp[i, j] + val) % MOD;
                    nextDp[divisor1, j] = (nextDp[divisor1, j] + val) % MOD;
                    nextDp[i, divisor2] = (nextDp[i, divisor2] + val) % MOD;
                }
            }
            dp = nextDp;
        }

        int ans = 0;
        for (int i = 1; i <= m; i++)
        {
            ans = (ans + dp[i, i]) % MOD;
        }

        return ans;
    }

    private int GCD(int a, int b)
    {
        while (b != 0)
        {
            int temp = a;
            a = b;
            b = temp % b;
        }

        return a;
    }
}