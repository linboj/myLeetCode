public class Solution
{
    public int MinOperations(int[] nums)
    {
        int n = nums.Length;
        if (n == 1) return 0;

        int idx0 = -1;

        for (int i = 0; i < n; i++)
        {
            if (nums[i] == 0)
            {
                idx0 = i;
                break;
            }
        }

        bool asc = true, desc = true;

        for (int i = 1; i < n; i++)
        {
            int val = nums[(idx0 + i) % n];

            if (val != i)
                asc = false;

            if (val != n - i)
                desc = false;

            if (!desc && !asc)
                return -1;
        }

        if (asc)
        {
            return Math.Min(idx0, n - idx0 + 2);
        }

        return Math.Min(n - idx0, idx0 + 2);
    }
}