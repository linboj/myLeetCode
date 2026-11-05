public class Solution
{
    public int MinMoves(int[] nums)
    {
        int max = int.MinValue;
        int sum = 0;

        foreach (var num in nums)
        {
            max = Math.Max(max, num);
            sum += num;
        }

        return max * nums.Length - sum;
    }
}