public class Solution
{
    public int SortPermutation(int[] nums)
    {
        int n = nums.Length;
        int ans = int.MaxValue;

        for (int i = 0; i < n; i++)
        {
            if (nums[i] != i)
                ans &= nums[i];
        }

        return ans == int.MaxValue ? 0 : ans;
    }
}