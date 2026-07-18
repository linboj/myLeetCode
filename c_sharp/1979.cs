public class Solution
{
    public int FindGCD(int[] nums)
    {
        int min = int.MaxValue, max = int.MinValue;

        foreach (var num in nums)
        {
            min = Math.Min(min, num);
            max = Math.Max(max, num);
        }

        while (min > 0)
        {
            int temp = max;
            max = min;
            min = temp % min;
        }

        return max;
    }
}