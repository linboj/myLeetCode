public class Solution
{
    public bool UniformArray(int[] nums1)
    {
        bool allOdd = true, allEven = true;
        int min = int.MaxValue;

        foreach (var num in nums1)
        {
            if (num % 2 == 0)
                allOdd = false;
            else
                allEven = false;

            min = Math.Min(min, num);
        }

        return allEven || allOdd || min % 2 == 1;
    }
}