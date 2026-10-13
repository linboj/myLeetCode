public class Solution
{
    private const int MOD = 1_000_000_007;
    public int MaxSum(IList<int> nums, int k)
    {
        int[] cnts = new int[30];

        foreach (var num in nums)
        {
            for (int i = 0; i < 30; i++)
            {
                cnts[i] += ((num >> i) & 1);
            }
        }

        long ans = 0;
        for (int i = 0; i < k; i++)
        {
            long cur = 0;

            for (int j = 29; j >= 0; j--)
            {
                if (cnts[j] > 0)
                {
                    cur += 1L << j;
                    cnts[j]--;
                }
            }

            ans = (ans + cur * cur) % MOD;
        }

        return (int)ans;
    }
}