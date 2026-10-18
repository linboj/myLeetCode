public class Solution
{
    private const int MOD = 1_000_000_007;
    private long[][] cTable;

    public int NumOfWays(int[] nums)
    {
        int n = nums.Length;
        cTable = new long[n][];
        for (int i = 0; i < n; i++)
        {
            cTable[i] = new long[n];
            cTable[i][0] = cTable[i][i] = 1;
        }

        for (int i = 2; i < n; i++)
        {
            for (int j = 1; j < i; j++)
            {
                cTable[i][j] = (cTable[i - 1][j - 1] + cTable[i - 1][j]) % MOD;
            }
        }

        List<int> arrList = new List<int>(nums);
        return (int)((Dfs(arrList) - 1) % MOD);
    }

    private long Dfs(List<int> nums)
    {
        int n = nums.Count;
        if (n < 3) return 1;

        List<int> left = new();
        List<int> right = new();

        for (int i = 1; i < n; i++)
        {
            if (nums[0] > nums[i])
                left.Add(nums[i]);
            else
                right.Add(nums[i]);
        }

        long waysL = Dfs(left);
        long waysR = Dfs(right);

        return waysL * waysR % MOD * cTable[n - 1][left.Count] % MOD;
    }
}