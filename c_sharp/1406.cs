public class Solution
{
    public string StoneGameIII(int[] stoneValue)
    {
        int n = stoneValue.Length;
        int[] dp = new int[4];

        for (int i = n - 1; i >= 0; i--)
        {
            dp[i & 3] = int.MinValue;
            int sum = 0;

            for (int j = 1; j <= 3 && i + j <= n; j++)
            {
                sum += stoneValue[i + j - 1];
                dp[i & 3] = Math.Max(dp[i & 3], sum - dp[(i + j) & 3]);
            }
        }

        if (dp[0] > 0)
            return "Alice";
        else if (dp[0] < 0)
            return "Bob";
        else
            return "Tie";
    }
}