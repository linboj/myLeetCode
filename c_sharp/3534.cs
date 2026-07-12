public class Solution
{
    public int[] PathExistenceQueries(int n, int[] nums, int maxDiff, int[][] queries)
    {
        int[][] sorted = new int[n][];

        for (int i = 0; i < n; i++)
        {
            sorted[i] = [nums[i], i];
        }

        Array.Sort(sorted, (a, b) => a[0].CompareTo(b[0]));

        int[] seq = new int[n];
        for (int i = 0; i < n; i++)
        {
            seq[sorted[i][1]] = i;
        }

        int[][] st = new int[n][];
        int r = 0;

        for (int i = 0; i < n; i++)
        {
            st[i] = new int[18];

            if (r < i) r = i;
            while (r + 1 < n && sorted[r + 1][0] - sorted[r][0] <= maxDiff && sorted[r + 1][0] - sorted[i][0] <= maxDiff)
                r++;

            st[i][0] = r;
        }

        for (int j = 1; j < 18; j++)
        {
            for (int i = 0; i < n; i++)
            {
                st[i][j] = st[st[i][j - 1]][j - 1];
            }
        }

        int m = queries.Length;
        int[] ans = new int[m];

        for (int i = 0; i < m; i++)
        {
            int x = seq[queries[i][0]];
            int y = seq[queries[i][1]];

            if (x > y)
            {
                (x, y) = (y, x);
            }

            if (x == y)
            {
                ans[i] = 0;
                continue;
            }

            int cur = x;
            int steps = 0;

            for (int j = 17; j >= 0; j--)
            {
                if (st[cur][j] < y)
                {
                    cur = st[cur][j];
                    steps += 1 << j;
                }
            }

            ans[i] = (st[cur][0] >= y) ? steps + 1 : -1;
        }

        return ans;
    }
}