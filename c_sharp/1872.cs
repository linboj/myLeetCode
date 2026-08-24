public class Solution
{
    public int StoneGameVIII(int[] stones)
    {
        int n = stones.Length;
        for (int i = 1; i < n; i++)
        {
            stones[i] += stones[i - 1];
        }

        int dp = stones[n - 1];
        for (int i = n - 2; i >= 1; i--)
        {
            dp = Math.Max(dp, stones[i] - dp);
        }

        return dp;
    }
}