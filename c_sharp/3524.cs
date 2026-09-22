public class Solution
{
    public long[] ResultArray(int[] nums, int k)
    {
        int n = nums.Length;
        long[] ans = new long[k];
        long[] dp = new long[k];

        for (int i = 0; i < n; i++)
        {
            long[] cur = new long[k];
            cur[nums[i] % k]++;

            for (int r = 0; r < k; r++)
            {
                cur[(int)((long)r * nums[i] % k)] += dp[r];
            }

            dp = cur;

            for (int r = 0; r < k; r++)
            {
                ans[r] += dp[r];
            }
        }

        return ans;
    }
}