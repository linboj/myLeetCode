public class Solution
{
    public int MinScore(int n, int[][] roads)
    {
        DisjointSet disjoint = new(n);
        foreach (var road in roads)
        {
            disjoint.Union(road[0] - 1, road[1] - 1);
        }

        int ans = int.MaxValue;
        foreach (var road in roads)
        {
            if (disjoint.Find(road[0] - 1) == 0)
            {
                ans = Math.Min(ans, road[2]);
            }
        }

        return ans;
    }
}

public class DisjointSet
{
    private int[] parents;

    public DisjointSet(int n)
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

        if (yp != xp)
        {
            if (xp < yp)
            {
                parents[yp] = xp;
            }
            else
            {
                parents[xp] = yp;
            }
        }
    }
}