public class Solution
{
    public int MinimizeSum(int[] nums)
    {
        int mn1 = int.MaxValue, mn2 = int.MaxValue, mn3 = int.MaxValue;
        int mx1 = int.MinValue, mx2 = int.MinValue, mx3 = int.MinValue;

        foreach (var num in nums)
        {
            if (num > mx1)
            {
                mx3 = mx2;
                mx2 = mx1;
                mx1 = num;
            }
            else if (num > mx2)
            {
                mx3 = mx2;
                mx2 = num;
            }
            else if (num > mx3)
            {
                mx3 = num;
            }

            if (num < mn1)
            {
                mn3 = mn2;
                mn2 = mn1;
                mn1 = num;
            }
            else if (num < mn2)
            {
                mn3 = mn2;
                mn2 = num;
            }
            else if (num < mn3)
            {
                mn3 = num;
            }
        }
        return Math.Min(mx1 - mn3, Math.Min(mx2 - mn2, mx3 - mn1));
    }
}