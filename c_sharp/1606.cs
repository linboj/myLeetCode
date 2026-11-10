public class Solution
{
    public IList<int> BusiestServers(int k, int[] arrival, int[] load)
    {
        int n = arrival.Length;
        int[] cnt = new int[k];
        int max = 0;

        SortedSet<int> servers = new();
        PriorityQueue<int[], int> heap = new();

        for (int i = 0; i < k; i++)
        {
            servers.Add(i);
        }

        for (int i = 0; i < n; i++)
        {
            while (heap.Count > 0 && heap.Peek()[1] <= arrival[i])
            {
                var item = heap.Dequeue();
                servers.Add(item[0]);
            }

            int server = i % k;
            if (servers.Count == 0) continue;

            if (!servers.Contains(server))
            {
                if (servers.Max > server)
                {
                    var newS = servers.GetViewBetween(server + 1, servers.Max);
                    if (newS.Count > 0)
                        server = newS.Min;
                    else
                        server = servers.Min;
                }
                else
                {
                    server = servers.Min;
                }
            }

            int finalTime = arrival[i] + load[i];
            heap.Enqueue([server, finalTime], finalTime);
            servers.Remove(server);
            cnt[server]++;

            max = Math.Max(max, cnt[server]);
        }

        List<int> ans = new List<int>();
        for (int i = 0; i < k; i++)
        {
            if (cnt[i] == max)
                ans.Add(i);
        }

        return ans;
    }
}