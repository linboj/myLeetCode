public class Solution
{
    public int MinOperations(int[] nums, int x)
    {
        int t = -x, n = nums.Length;

        foreach (var num in nums)
        {
            t += num;
        }

        if (t < 0) return -1;
        if (t == 0) return n;

        int max = -1, i = 0, s = 0;
        for (int j = 0; j < n; j++)
        {
            s += nums[j];

            while (s > t)
                s -= nums[i++];

            if (s == t)
                max = Math.Max(max, j - i + 1);
        }

        return max < 0 ? -1 : n - max;
    }
}