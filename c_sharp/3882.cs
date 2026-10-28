public class Solution
{
    public int MinCost(int[][] grid)
    {
        int n = grid.Length, m = grid[0].Length;

        bool[][] dp = new bool[m][];
        for (int i = 0; i < m; i++)
        {
            dp[i] = new bool[1024];
        }

        bool[] next = new bool[1024];

        dp[0][grid[0][0]] = true;

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                if (i == 0 && j == 0) continue;

                int val = grid[i][j];
                Array.Fill(next, false);

                for (int k = 0; k < 1024; k++)
                {
                    if (dp[j][k] || (j > 0 && dp[j - 1][k]))
                        next[k ^ val] = true;
                }

                Array.Copy(next, dp[j], 1024);
            }
        }

        for (int i = 0; i < 1024; i++)
        {
            if (dp[m - 1][i])
                return i;
        }

        return 0;
    }
}