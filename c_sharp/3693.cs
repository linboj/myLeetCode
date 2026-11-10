public class Solution
{
    public int ClimbStairs(int n, int[] costs)
    {
        int c0 = 0, c1 = 0, c2 = 0;

        foreach (var cost in costs)
        {
            int cur = int.MaxValue;
            cur = Math.Min(cur, c2 + cost + 1);
            cur = Math.Min(cur, c1 + cost + 4);
            cur = Math.Min(cur, c0 + cost + 9);

            c0 = c1;
            c1 = c2;
            c2 = cur;
        }

        return c2;
    }
}