public class Solution
{
    public int MaxLength(int[] nums)
    {
        int n = nums.Length;
        int ans = 2;
        int prodVal = 1;
        int start = 0, end = 0;

        while (end < n)
        {
            while (GCD(prodVal, nums[end]) > 1)
            {
                prodVal /= nums[start++];
            }

            prodVal *= nums[end];
            ans = Math.Max(ans, end - start + 1);
            end++;
        }
        return ans;
    }

    private int GCD(int a, int b)
    {
        while (b > 0)
        {
            int tmp = a;
            a = b;
            b = tmp % b;
        }

        return a;
    }
}