public class Solution
{
    public int MaxSelectedElements(int[] nums)
    {
        Array.Sort(nums);
        Dictionary<int, int> dp = new();

        int ans = 0;
        foreach (var num in nums)
        {
            dp.TryGetValue(num - 1, out int prev);
            dp.TryGetValue(num, out int cur);
            dp.TryGetValue(num + 1, out int next);
            dp[num + 1] = Math.Max(next, cur + 1);
            dp[num] = Math.Max(cur, prev + 1);
            ans = Math.Max(ans, Math.Max(dp[num], dp[num + 1]));
        }
        return ans;
    }
}