public class Solution
{
    public long MaxProduct(int[] nums)
    {
        long max = 0;
        long max2 = 0;

        foreach (var num in nums)
        {
            int abs = Math.Abs(num);
            if (abs > max)
            {
                max2 = max;
                max = abs;
            }
            else if (abs > max2)
            {
                max2 = abs;
            }
        }

        return max * max2 * 100_000;
    }
}