public class Solution
{
    public int MinMoves2(int[] nums)
    {
        int n = nums.Length;
        Array.Sort(nums);

        int median = nums[n / 2];

        int ans = 0;

        foreach (var num in nums)
        {
            ans += Math.Abs(num - median);
        }

        return ans;
    }
}