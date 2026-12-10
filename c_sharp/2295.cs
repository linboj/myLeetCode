public class Solution
{
    public int[] ArrayChange(int[] nums, int[][] operations)
    {
        int n = nums.Length;
        Dictionary<int, int> dict = new();
        for (int i = 0; i < n; i++)
        {
            dict[nums[i]] = i;
        }

        foreach (var opt in operations)
        {
            int idx = dict[opt[0]];
            dict[opt[1]] = idx;
            nums[idx] = opt[1];
        }

        return nums;
    }
}