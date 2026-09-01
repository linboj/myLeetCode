public class Solution
{
    private readonly int[][] dirs = [[0, 1], [1, 0], [0, -1], [-1, 0]];
    public int MinMoves(string[] classroom, int energy)
    {
        int n = classroom.Length, m = classroom[0].Length;
        int[,] id = new int[n, m];
        int sr = 0, sc = 0, cnt = 0;
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                if (classroom[i][j] == 'S')
                {
                    sr = i;
                    sc = j;
                }
                else if (classroom[i][j] == 'L')
                {
                    id[i, j] = 1 << cnt;
                    cnt++;
                }
            }
        }
        int full = 1 << cnt;
        int[,,] bestE = new int[n, m, full];
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                for (int k = 0; k < full; k++)
                {
                    bestE[i, j, k] = -1;
                }
            }
        }
        bestE[sr, sc, 0] = energy;

        Queue<(int r, int c, int m, int e, int steps)> q = new();
        q.Enqueue((sr, sc, 0, energy, 0));
        while (q.Count > 0)
        {
            var t = q.Dequeue();
            if (t.m == full - 1) return t.steps;

            if (t.e == 0) continue;

            foreach (var dir in dirs)
            {
                int nr = t.r + dir[0];
                int nc = t.c + dir[1];
                if (nr < 0 || nr >= n || nc < 0 || nc >= m || classroom[nr][nc] == 'X') continue;

                int ne = classroom[nr][nc] == 'R' ? energy : t.e - 1;
                int nm = t.m | id[nr, nc];
                if (ne > bestE[nr, nc, nm])
                {
                    bestE[nr, nc, nm] = ne;
                    q.Enqueue((nr, nc, nm, ne, t.steps + 1));
                }
            }
        }

        return -1;
    }
}