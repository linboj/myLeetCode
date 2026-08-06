public class Solution
{
    public IList<int> RemainingMethods(int n, int k, int[][] invocations)
    {
        var adj = new List<int>[n];
        for (int i = 0; i < n; i++)
        {
            adj[i] = new();
        }
        int[] degree = new int[n];

        foreach (var item in invocations)
        {
            adj[item[0]].Add(item[1]);
            degree[item[1]]++;
        }

        Queue<int> q = new();
        q.Enqueue(k);
        bool[] suspicious = new bool[n];
        suspicious[k] = true;

        while (q.Count > 0)
        {
            int u = q.Dequeue();
            foreach (var v in adj[u])
            {
                degree[v]--;

                if (!suspicious[v])
                {
                    q.Enqueue(v);
                    suspicious[v] = true;
                }
            }
        }

        bool keepAll = false;
        List<int> ans = new();

        for (int i = 0; i < n; i++)
        {
            if (suspicious[i] && degree[i] > 0)
            {
                keepAll = true;
                break;
            }
            else if (!suspicious[i])
            {
                ans.Add(i);
            }
        }

        if (keepAll)
        {
            List<int> all = new(n);
            for (int i = 0; i < n; i++)
            {
                all.Add(i);
            }
            return all;
        }

        return ans;
    }
}