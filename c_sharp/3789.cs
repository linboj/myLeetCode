public class Solution
{
    public long MinimumCost(int cost1, int cost2, int costBoth, int need1, int need2)
    {
        long ans = 0;
        int nf = Math.Min(need1, need2);

        ans += (long)Math.Min(costBoth, cost1 + cost2) * nf;
        need1 -= nf;
        need2 -= nf;

        ans += (long)Math.Min(cost1, costBoth) * need1;
        ans += (long)Math.Min(cost2, costBoth) * need2;

        return ans;
    }
}