public class Solution
{
    public IList<int> TargetIndices(int[] nums, int target)
    {
        int eq = 0, lt = 0;

        foreach (var num in nums)
        {
            if (num == target)
                eq++;
            else if (num < target)
                lt++;
        }

        // return [.. Enumerable.Range(lt, eq)];
        List<int> ans = new();
        for (int i = 0; i < eq; i++)
        {
            ans.Add(i + lt);
        }

        return ans;
    }
}