public class Solution
{
    public int MissingMultiple(int[] nums, int k)
    {
        HashSet<int> set = new(nums);
        int cur = k;

        while (set.Contains(cur))
        {
            cur += k;
        }

        return cur;
    }
}