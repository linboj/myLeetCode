public class Solution
{
    public int MissingInteger(int[] nums)
    {
        int n = nums.Length;
        int cur = nums[0], sum = cur;
        int idx = 1;

        while (idx < n && cur + 1 == nums[idx])
        {
            cur = nums[idx++];
            sum += cur;
        }

        HashSet<int> set = new();
        for (int i = idx - 1; i < n; i++)
        {
            set.Add(nums[i]);
        }

        while (set.Contains(sum))
        {
            sum++;
        }

        return sum;
    }
}