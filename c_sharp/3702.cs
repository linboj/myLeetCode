public class Solution
{
    public int LongestSubsequence(int[] nums)
    {
        int n = nums.Length;
        int cur = 0;
        bool all0s = true;

        foreach (var num in nums)
        {
            cur ^= num;
            if (num != 0)
                all0s = false;
        }

        if (cur > 0)
            return n;

        return all0s ? 0 : n - 1;
    }
}