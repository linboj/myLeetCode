public class Solution
{
    public int MinimumDeletions(int[] nums)
    {
        int n = nums.Length;
        if (n <= 2) return n;

        int maxIdx = 0, minIdx = 0;

        for (int i = 0; i < n; i++)
        {
            int num = nums[i];
            if (num > nums[maxIdx])
                maxIdx = i;

            if (num < nums[minIdx])
                minIdx = i;
        }

        int l = Math.Min(maxIdx, minIdx);
        int r = Math.Max(maxIdx, minIdx);

        return Math.Min(l + 1 + n - r, Math.Min(n - l, r + 1));
    }
}