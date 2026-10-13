public class Solution
{
    public long MaxAlternatingSum(int[] nums)
    {
        int n = nums.Length;

        for (int i = 0; i < n; i++)
        {
            nums[i] = nums[i] * nums[i];
        }

        Array.Sort(nums);
        long ans = 0;
        if (n % 2 == 1) ans += nums[n / 2];
        for (int i = 0; i < n / 2; i++)
        {
            ans += nums[n - 1 - i] - nums[i];
        }

        return ans;
    }
}