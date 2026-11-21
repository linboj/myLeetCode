public class Solution
{
    public int[] FindSubtreeSizes(int[] parent, string s)
    {
        int n = parent.Length;
        List<int>[] adj = new List<int>[n];
        for (int i = 0; i < n; i++)
        {
            adj[i] = new();
        }
        for (int i = 1; i < n; i++)
        {
            adj[parent[i]].Add(i);
        }

        int[] newParent = new int[n];
        int[] charAncestor = new int[26];
        Array.Copy(parent, newParent, n);
        Array.Fill(charAncestor, -1);

        DFSForNewParent(s, adj, newParent, charAncestor, 0);

        for (int i = 0; i < n; i++)
        {
            adj[i].Clear();
        }

        for (int i = 1; i < n; i++)
        {
            adj[newParent[i]].Add(i);
        }

        int[] sizes = new int[n];
        DFSForSize(adj, sizes, 0);

        return sizes;
    }

    private void DFSForNewParent(string s, List<int>[] adj, int[] newParent, int[] charAncestor, int cur)
    {
        int c = s[cur] - 'a';
        int prev = charAncestor[c];
        if (prev != -1)
        {
            newParent[cur] = prev;
        }
        charAncestor[c] = cur;

        foreach (var item in adj[cur])
        {
            DFSForNewParent(s, adj, newParent, charAncestor, item);
        }

        charAncestor[c] = prev;
    }

    private void DFSForSize(List<int>[] adj, int[] sizes, int cur)
    {
        int size = 1;

        foreach (var item in adj[cur])
        {
            DFSForSize(adj, sizes, item);
            size += sizes[item];
        }

        sizes[cur] = size;
    }
}