public class Solution
{
    public int MaxBuilding(int n, int[][] restrictions)
    {
        List<int[]> rs = new(restrictions);

        rs.Add(new int[] { 1, 0 });
        rs.Sort((a, b) => a[0].CompareTo(b[0]));

        if (rs[^1][0] != n)
            rs.Add(new int[] { n, n - 1 });

        int m = rs.Count;

        for (int i = 1; i < m; i++)
        {
            int dist = rs[i][0] - rs[i - 1][0];
            rs[i][1] = Math.Min(rs[i][1], rs[i - 1][1] + dist);
        }

        for (int i = m - 2; i >= 0; i--)
        {
            int dist = rs[i + 1][0] - rs[i][0];
            rs[i][1] = Math.Min(rs[i][1], rs[i + 1][1] + dist);
        }

        int ans = 0;
        for (int i = 0; i < m - 1; i++)
        {
            int dist = rs[i + 1][0] - rs[i][0];
            int best = (dist + rs[i][1] + rs[i + 1][1]) / 2;
            ans = Math.Max(ans, best);
        }

        return ans;
    }
}