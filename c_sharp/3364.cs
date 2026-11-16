public class Solution
{
    public int MinimumSumSubarray(IList<int> nums, int l, int r)
    {
        int n = nums.Count;
        int[] prefixSum = new int[n + 1];

        for (int i = 0; i < n; i++)
        {
            prefixSum[i + 1] = prefixSum[i] + nums[i];
        }

        int ans = int.MaxValue;
        for (int len = l; len <= r; len++)
        {
            for (int start = 0; start + len <= n; start++)
            {
                int sum = prefixSum[start + len] - prefixSum[start];
                if (sum > 0)
                    ans = Math.Min(ans, sum);
            }
        }

        return ans == int.MaxValue ? -1 : ans;
    }
}