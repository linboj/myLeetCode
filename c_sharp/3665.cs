public class Solution
{
    private const int MOD = 1_000_000_007;
    public int UniquePaths(int[][] grid)
    {
        int n = grid.Length, m = grid[0].Length;
        long[][] dp = new long[m][];

        for (int i = 0; i < m; i++)
        {
            dp[i] = new long[2];
        }

        dp[0][0] = 1;

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                if (i > 0)
                {
                    if (grid[i - 1][j] == 0)
                        dp[j][0] = (dp[j][0] + dp[j][1]) % MOD;
                    else
                        dp[j][0] = dp[j][1];
                }

                if (j > 0)
                {
                    if (grid[i][j - 1] == 0)
                        dp[j][1] = (dp[j - 1][0] + dp[j - 1][1]) % MOD;
                    else
                        dp[j][1] = dp[j - 1][0];
                }
            }
        }

        return (int)((dp[m - 1][0] + dp[m - 1][1]) % MOD);
    }
}

public class Solution2
{
    private const int MOD = 1_000_000_007;
    public int UniquePaths(int[][] grid)
    {
        int m = grid[0].Length;
        int[] down = new int[m];
        down[0] = 1;

        foreach (var row in grid)
        {
            int right = 0;
            for (int j = 0; j < m; j++)
            {
                if (row[j] == 1)
                {
                    int t = right;
                    right = down[j];
                    down[j] = t;
                }
                else
                {
                    right = down[j] = (right + down[j]) % MOD;
                }
            }
        }

        return down[m - 1];
    }
}