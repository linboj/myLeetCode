public class Solution
{
    public IList<int> FindMissingElements(int[] nums)
    {
        int max = int.MinValue, min = int.MaxValue;
        int[] cnts = new int[101];

        foreach (var num in nums)
        {
            max = Math.Max(max, num);
            min = Math.Min(min, num);
            cnts[num]++;
        }

        List<int> ans = new();
        for (int i = min; i <= max; i++)
        {
            if (cnts[i] == 0)
                ans.Add(i);
        }

        return ans;
    }
}