public class Solution
{
    public int CountPyramids(int[][] grid)
    {
        int m = grid.Length, n = grid[0].Length;
        int[][] dp = new int[m][];
        int ans = 0;
        for (int i = 0; i < m; i++)
        {
            dp[i] = new int[n];
        }

        for (int i = m - 1; i >= 0; i--)
        {
            for (int j = 0; j < n; j++)
            {
                if (grid[i][j] == 0)
                {
                    dp[i][j] = -1;
                }
                else if (i == m - 1 || j == n - 1 || j == 0)
                {
                    dp[i][j] = 0;
                }
                else
                {
                    dp[i][j] = Math.Min(dp[i + 1][j - 1], Math.Min(dp[i + 1][j], dp[i + 1][j + 1])) + 1;
                    ans += dp[i][j];
                }
            }
        }

        for (int i = 0; i < m; i++)
        {
            for (int j = 0; j < n; j++)
            {
                if (grid[i][j] == 0)
                {
                    dp[i][j] = -1;
                }
                else if (i == 0 || j == n - 1 || j == 0)
                {
                    dp[i][j] = 0;
                }
                else
                {
                    dp[i][j] = Math.Min(dp[i - 1][j - 1], Math.Min(dp[i - 1][j], dp[i - 1][j + 1])) + 1;
                    ans += dp[i][j];
                }
            }
        }

        return ans;
    }
}

public class Solution2
{
    public int CountPyramids(int[][] grid)
    {
        int m = grid.Length, n = grid[0].Length;
        int[][] flipped = new int[m][];
        for (int i = 0; i < m; i++)
        {
            var row = (int[])grid[m - 1 - i].Clone();
            Array.Reverse(row);
            flipped[i] = row;
        }

        return Count(grid) + Count(flipped);
    }

    private int Count(int[][] grid)
    {
        int n = grid[0].Length;
        int ans = 0;
        int[] cur = new int[n], prev = new int[n];
        foreach (var row in grid)
        {
            cur[0] = row[0];
            cur[n - 1] = row[n - 1];
            for (int c = 1; c < n - 1; c++)
            {
                int above = Math.Min(prev[c - 1], Math.Min(prev[c], prev[c + 1]));
                cur[c] = row[c] * (above + 1);
                ans += row[c] * above;
            }

            (prev, cur) = (cur, prev);
        }

        return ans;
    }
}