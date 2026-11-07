public class Solution
{
    public int[] AssignTasks(int[] servers, int[] tasks)
    {
        int n = tasks.Length;
        int[] ans = new int[n];
        PriorityQueue<int, (int idx, int priority)> idle = new(
            Comparer<(int idx, int priority)>.Create(
                (a, b) => a.priority == b.priority ? a.idx.CompareTo(b.idx) : a.priority.CompareTo(b.priority))
                );
        PriorityQueue<(int idx, int time), int> busy = new();

        for (int i = 0; i < servers.Length; i++)
        {
            idle.Enqueue(i, (i, servers[i]));
        }

        int cur = 0;
        for (int i = 0; i < n; i++)
        {
            int time = tasks[i];

            if (idle.Count == 0)
                cur = busy.Peek().time;
            else
                cur = Math.Max(cur, i);

            while (busy.Count > 0 && busy.Peek().time == cur)
            {
                var item = busy.Dequeue();
                idle.Enqueue(item.idx, (item.idx, servers[item.idx]));
            }

            int idx = idle.Dequeue();
            ans[i] = idx;
            int available = cur + time;
            busy.Enqueue((idx, available), available);
        }

        return ans;
    }
}