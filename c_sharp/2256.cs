public class Solution
{
    public int MinimumAverageDifference(int[] nums)
    {
        int n = nums.Length;
        long rSum = 0;
        foreach (var num in nums)
        {
            rSum += num;
        }

        long lSum = 0;
        int ans = 0;
        long minDiff = int.MaxValue;
        for (int i = 0; i < n; i++)
        {
            lSum += nums[i];
            rSum -= nums[i];

            long lAvg = lSum / (i + 1);
            long rAvg = rSum / Math.Max(1, n - i - 1);
            long diff = Math.Abs(lAvg - rAvg);
            if (minDiff > diff)
            {
                minDiff = diff;
                ans = i;
            }
        }

        return ans;
    }
}