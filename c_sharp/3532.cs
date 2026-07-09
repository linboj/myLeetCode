public class Solution
{
    public bool[] PathExistenceQueries(int n, int[] nums, int maxDiff, int[][] queries)
    {
        var dsu = new DSU(n);

        for (int i = 1; i < n; i++)
        {
            if (nums[i] - nums[i - 1] <= maxDiff)
                dsu.Union(i, i - 1);
        }

        int m = queries.Length;
        var ans = new bool[m];
        for (int i = 0; i < m; i++)
        {
            int x = queries[i][0];
            int y = queries[i][1];

            ans[i] = dsu.Find(x) == dsu.Find(y);
        }

        return ans;
    }
}

public class DSU
{
    private int[] parents;

    public DSU(int n)
    {
        parents = new int[n];
        for (int i = 0; i < n; i++)
        {
            parents[i] = i;
        }
    }

    public int Find(int x)
    {
        if (parents[x] == x)
            return x;

        return parents[x] = Find(parents[x]);
    }

    public void Union(int x, int y)
    {
        int xp = Find(x);
        int yp = Find(y);

        if (xp > yp)
            parents[xp] = yp;
        else if (xp < yp)
            parents[yp] = xp;
    }
}