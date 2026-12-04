using System.Text;

public class Solution
{
    public string SmallestStringWithSwaps(string s, IList<IList<int>> pairs)
    {
        int n = s.Length;
        var dsu = new DSU(n);
        foreach (var pair in pairs)
        {
            dsu.Union(pair[0], pair[1]);
        }

        int[] parents = new int[n];
        StringBuilder[] letters = new StringBuilder[n];
        for (int i = 0; i < n; i++)
        {
            int parent = dsu.Find(i);
            parents[i] = parent;
            if (letters[parent] == null) letters[parent] = new();
            letters[parent].Append(s[i]);
        }

        foreach (var item in letters)
        {
            if (item == null) continue;
            char[] sorted = item.ToString().ToCharArray();
            Array.Sort(sorted);
            Array.Reverse(sorted);
            item.Clear();
            item.Append(sorted);
        }

        var ans = new StringBuilder();
        foreach (var parent in parents)
        {
            var letter = letters[parent];
            ans.Append(letter[^1]);
            letter.Length--;
        }
        return ans.ToString();
    }
}

public class DSU
{
    private int n;
    private int[] parents;
    public DSU(int _n)
    {
        n = _n;
        parents = new int[_n];
        for (int i = 0; i < n; i++)
        {
            parents[i] = i;
        }
    }

    public int Find(int x)
    {
        if (parents[x] == x) return x;

        return parents[x] = Find(parents[x]);
    }

    public void Union(int x, int y)
    {
        int xp = Find(x);
        int yp = Find(y);

        if (xp == yp) return;

        if (xp > yp)
        {
            (xp, yp) = (yp, xp);
        }

        parents[yp] = xp;
    }
}