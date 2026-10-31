public class Solution
{
    public int ShortestPath(int n, int[][] edges, string labels, int k)
    {
        var adjs = new List<(int v, int w)>[n];
        foreach (var item in edges)
        {
            if (adjs[item[0]] is null) adjs[item[0]] = new List<(int v, int w)>();
            adjs[item[0]].Add((item[1], item[2]));
        }

        int[][] dis = new int[n][];

        for (int i = 0; i < n; i++)
        {
            dis[i] = new int[k];
            Array.Fill(dis[i], int.MaxValue);
        }

        dis[0][0] = 0;
        PriorityQueue<(int d, int x, int cnt), int> pq = new();
        pq.Enqueue((0, 0, 0), 0);

        while (pq.Count > 0)
        {
            var (d, x, cnt) = pq.Dequeue();

            if (d > dis[x][cnt]) continue;

            if (x == n - 1) return d;

            if (adjs[x] is null) continue;

            foreach (var (y, w) in adjs[x])
            {
                int newCnt = labels[x] == labels[y] ? cnt + 1 : 0;
                if (newCnt >= k) continue;

                int newD = d + w;
                if (newD < dis[y][newCnt])
                {
                    dis[y][newCnt] = newD;
                    pq.Enqueue((newD, y, newCnt), newD);
                }
            }
        }

        return -1;
    }
}