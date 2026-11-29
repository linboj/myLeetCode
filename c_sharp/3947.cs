public class Solution
{
    public int MaximumSaleItems(int[][] items, int budget)
    {
        Array.Sort(items, (a, b) => a[1].CompareTo(b[1]));
        int mx = 0;
        foreach (var item in items)
        {
            mx = Math.Max(mx, item[0]);
        }

        int[] freq = new int[mx + 1];
        foreach (var item in items)
        {
            freq[item[0]]++;
        }

        for (int i = 1; i <= mx; i++)
        {
            if (freq[i] > 0)
            {
                for (int j = i * 2; j <= mx; j += i)
                {
                    freq[i] += freq[j];
                }
            }
        }

        int mn = items[0][1];
        int ans = 0;
        foreach (var item in items)
        {
            int f = item[0], p = item[1];
            if (p - mn > mn) break;

            int cnt = freq[f] - 1;
            int take = Math.Min(cnt, budget / p);
            ans += take * 2;
            budget -= p * take;
        }
        ans += budget / mn;
        return ans;
    }
}