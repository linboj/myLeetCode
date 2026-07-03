public class Solution
{
    private int[][] DIRS = [[1, 0], [-1, 0], [0, 1], [0, -1]];
    public bool FindSafeWalk(IList<IList<int>> grid, int health)
    {
        int n = grid.Count, m = grid[0].Count;
        PriorityQueue<int[], int> pq = new();

        pq.Enqueue([0, 0, grid[0][0]], grid[0][0]);
        grid[0][0] = -1;

        while (pq.Count > 0)
        {
            var cur = pq.Dequeue();

            if (cur[0] == n - 1 && cur[1] == m - 1)
                return health > cur[2];

            foreach (var dir in DIRS)
            {
                int di = cur[0] + dir[0];
                int dj = cur[1] + dir[1];
                if (di < 0 || di >= n || dj < 0 || dj >= m || grid[di][dj] == -1) continue;

                int dh = cur[2] + grid[di][dj];
                if (dh > health) continue;
                grid[di][dj] = -1;
                pq.Enqueue([di, dj, dh], dh);
            }
        }

        return false;
    }
}