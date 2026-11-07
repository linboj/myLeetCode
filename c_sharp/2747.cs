public class Solution
{
    public int[] CountServers(int n, int[][] logs, int x, int[] queries)
    {
        Array.Sort(logs, (a, b) => a[1].CompareTo(b[1]));

        int m = queries.Length;
        int[] ids = Enumerable.Range(0, m).ToArray();
        Array.Sort(ids, (i, j) => queries[i].CompareTo(queries[j]));

        int[] ans = new int[m];
        int[] cnt = new int[n + 1];
        int l = 0, r = 0, active = 0;

        foreach (var i in ids)
        {
            int q = queries[i];
            while (r < logs.Length && logs[r][1] <= q)
            {
                int id = logs[r++][0];
                if (cnt[id]++ == 0)
                    active++;
            }

            while (l < r && logs[l][1] < q - x)
            {
                int id = logs[l++][0];
                cnt[id]--;
                if (cnt[id] == 0)
                    active--;
            }

            ans[i] = n - active;
        }

        return ans;
    }
}