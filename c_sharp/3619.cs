public class Solution
{
    public int CountIslands(int[][] grid, int k)
    {
        int n = grid.Length, m = grid[0].Length;

        int ans = 0;
        for (int r = 0; r < n; r++)
        {
            for (int c = 0; c < m; c++)
            {
                if (grid[r][c] != 0 && DFS(grid, r, c) % k == 0)
                    ans++;
            }
        }
        return ans;
    }

    private long DFS(int[][] grid, int r, int c)
    {
        if (grid[r][c] == 0) return 0;

        long sum = grid[r][c];
        grid[r][c] = 0;
        if (r > 0) sum += DFS(grid, r - 1, c);
        if (c > 0) sum += DFS(grid, r, c - 1);
        if (r < grid.Length - 1) sum += DFS(grid, r + 1, c);
        if (c < grid[0].Length - 1) sum += DFS(grid, r, c + 1);

        return sum;
    }
}