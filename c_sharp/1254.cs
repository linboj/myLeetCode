public class Solution
{
    private int[][] DIRS = [[1, 0], [-1, 0], [0, 1], [0, -1]];
    public int ClosedIsland(int[][] grid)
    {
        int n = grid.Length, m = grid[0].Length;
        bool[][] seen = new bool[n][];
        for (int i = 0; i < n; i++)
        {
            seen[i] = new bool[m];
        }

        int ans = 0;
        for (int r = 0; r < n; r++)
        {
            for (int c = 0; c < m; c++)
            {
                if (grid[r][c] == 0 && !seen[r][c] && BFS(grid, seen, r, c))
                    ans++;
            }
        }

        return ans;
    }

    private bool BFS(int[][] grid, bool[][] seen, int r, int c)
    {
        int n = grid.Length, m = grid[0].Length;
        Queue<(int r, int c)> q = new();
        q.Enqueue((r, c));
        seen[r][c] = true;
        bool isClosed = true;

        while (q.Count > 0)
        {
            var (curR, curC) = q.Dequeue();

            foreach (var dir in DIRS)
            {
                int nextR = curR + dir[0];
                int nextC = curC + dir[1];

                if (nextR < 0 || nextR >= n || nextC < 0 || nextC >= m)
                    isClosed = false;
                else if (grid[nextR][nextC] == 0 && !seen[nextR][nextC])
                {
                    q.Enqueue((nextR, nextC));
                    seen[nextR][nextC] = true;
                }
            }
        }

        return isClosed;
    }
}

public class Solution2
{
    public int ClosedIsland(int[][] grid)
    {
        int n = grid.Length, m = grid[0].Length;
        for (int i = 0; i < n; i++)
        {
            DFS(grid, i, 0);
            DFS(grid, i, m - 1);
        }
        for (int i = 0; i < m; i++)
        {
            DFS(grid, 0, i);
            DFS(grid, n - 1, i);
        }

        int ans = 0;
        for (int r = 0; r < n; r++)
        {
            for (int c = 0; c < m; c++)
            {
                if (grid[r][c] == 0)
                {
                    ans++;
                    DFS(grid, r, c);
                }
            }
        }

        return ans;
    }

    private void DFS(int[][] grid, int r, int c)
    {
        if (grid[r][c] != 0) return;
        int n = grid.Length, m = grid[0].Length;
        grid[r][c] = 2;
        if (r > 0) DFS(grid, r - 1, c);
        if (c > 0) DFS(grid, r, c - 1);
        if (r < n - 1) DFS(grid, r + 1, c);
        if (c < m - 1) DFS(grid, r, c + 1);
    }
}