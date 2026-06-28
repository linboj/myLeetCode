public class Solution
{
    public int MaximumElementAfterDecrementingAndRearranging(int[] arr)
    {
        int n = arr.Length;
        int[] cnts = new int[n + 1];

        foreach (var num in arr)
        {
            cnts[Math.Min(n, num)]++;
        }

        int ans = 1;
        for (int i = 2; i <= n; i++)
        {
            ans = Math.Min(ans + cnts[i], i);
        }

        return ans;
    }
}