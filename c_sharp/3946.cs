public class Solution
{
    public int MaximumSaleItems(int[][] items, int budget)
    {
        int[] r = new int[budget + 1];
        int mn = int.MaxValue;
        foreach (var item in items)
        {
            int f = item[0], p = item[1];
            mn = Math.Min(mn, p);
            int cnt = 0;
            foreach (var other in items)
            {
                if (other[0] % f == 0)
                    cnt++;
            }

            for (int i = budget; i >= p; i--)
            {
                r[i] = Math.Max(r[i], r[i - p] + cnt);
            }
        }

        int ans = 0;
        for (int i = 0; i <= budget; i++)
        {
            ans = Math.Max(ans, r[i] + (budget - i) / mn);
        }

        return ans;
    }
}