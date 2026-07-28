public class Solution
{
    public int MaxProduct(int[] nums)
    {
        int max1 = int.MinValue, max2 = max1;

        foreach (var num in nums)
        {
            max2 = Math.Max(max2, Math.Min(max1, num));
            max1 = Math.Max(max1, num);
        }

        return (int)((long)(max1 - 1) * (max2 - 1));
    }
}