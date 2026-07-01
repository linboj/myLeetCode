public class Solution
{
    private readonly int[][] DIRS = [[0, 1], [0, -1], [1, 0], [-1, 0]];
    public int MaximumSafenessFactor(IList<IList<int>> grid)
    {
        int n = grid.Count;
        int[][] mat = new int[n][];
        Queue<int[]> q = new();

        for (int i = 0; i < n; i++)
        {
            mat[i] = new int[n];
            for (int j = 0; j < n; j++)
            {
                if (grid[i][j] == 1)
                {
                    mat[i][j] = 0;
                    q.Enqueue([i, j]);
                }
                else
                {
                    mat[i][j] = -1;
                }
            }
        }

        while (q.Count > 0)
        {
            int size = q.Count;
            while (size-- > 0)
            {
                int[] cur = q.Dequeue();
                foreach (var dir in DIRS)
                {
                    int di = cur[0] + dir[0];
                    int dj = cur[1] + dir[1];
                    int val = mat[cur[0]][cur[1]];

                    if (IsValidCell(n, di, dj) && mat[di][dj] == -1)
                    {
                        mat[di][dj] = val + 1;
                        q.Enqueue([di, dj]);
                    }
                }
            }
        }

        PriorityQueue<int[], int> pq = new();
        pq.Enqueue([0, 0, mat[0][0]], -mat[0][0]);

        mat[0][0] = -1;

        while (pq.Count > 0)
        {
            int[] cur = pq.Dequeue();

            if (cur[0] == n - 1 && cur[1] == n - 1)
            {
                return cur[2];
            }

            foreach (var dir in DIRS)
            {
                int di = dir[0] + cur[0];
                int dj = dir[1] + cur[1];
                if (IsValidCell(n, di, dj) && mat[di][dj] != -1)
                {
                    int s = Math.Min(mat[di][dj], cur[2]);
                    pq.Enqueue([di, dj, s], -s);
                    mat[di][dj] = -1;
                }
            }
        }

        return -1;
    }

    private bool IsValidCell(int n, int i, int j)
    {
        return i >= 0 && i < n && j >= 0 && j < n;
    }
}