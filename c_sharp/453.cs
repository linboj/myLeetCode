public class Solution
{
    public int MinMoves(int[] nums)
    {
        int min = nums[0];
        int sum = 0;

        foreach (var num in nums)
        {
            min = Math.Min(min, num);
            sum += num;
        }

        int ans = sum - min * nums.Length;

        return ans;
    }
}