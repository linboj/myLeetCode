public class Solution
{
    public long GcdSum(int[] nums)
    {
        int n = nums.Length;
        int[] prefix = new int[n];
        int max = 0;

        for (int i = 0; i < n; i++)
        {
            max = Math.Max(max, nums[i]);
            prefix[i] = GCD(nums[i], max);
        }

        Array.Sort(prefix);
        long ans = 0;
        for (int i = 0; i < n / 2; i++)
        {
            ans += GCD(prefix[i], prefix[n - i - 1]);
        }

        return ans;
    }

    private int GCD(int a, int b)
    {
        while (b > 0)
        {
            int temp = a;
            a = b;
            b = temp % b;
        }

        return a;
    }
}