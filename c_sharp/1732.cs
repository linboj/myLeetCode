public class Solution
{
    public int LargestAltitude(int[] gain)
    {
        int ans = 0;
        int sum = 0;

        foreach (var g in gain)
        {
            sum += g;
            ans = Math.Max(ans, sum);
        }

        return ans;
    }
}