public class Solution
{
    public IList<IList<int>> ShiftGrid(int[][] grid, int k)
    {
        int n = grid.Length, m = grid[0].Length;
        int total = n * m;
        k %= total;
        int[][] ans = new int[n][];

        for (int r = 0; r < n; r++)
        {
            ans[r] = new int[m];
        }

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                int newIdx = (i * m + j + k) % total;

                int newR = newIdx / m;
                int newC = newIdx % m;

                ans[newR][newC] = grid[i][j];
            }
        }

        return ans;
    }
}