public class Solution
{
    public int StoneGameII(int[] piles)
    {
        int n = piles.Length;
        int[] suffixSum = new int[n];
        Array.Copy(piles, suffixSum, n);
        int[][] memo = new int[n][];
        memo[n - 1] = new int[n];

        for (int i = n - 2; i >= 0; i--)
        {
            suffixSum[i] += suffixSum[i + 1];
            memo[i] = new int[n];
        }

        return MaxStones(suffixSum, 1, 0, memo);
    }

    private int MaxStones(int[] suffixSum, int maxTileNow, int curIdx, int[][] memo)
    {
        if (curIdx + 2 * maxTileNow >= suffixSum.Length) return suffixSum[curIdx];

        if (memo[curIdx][maxTileNow] > 0) return memo[curIdx][maxTileNow];
        int ans = int.MaxValue;

        for (int i = 1; i <= 2 * maxTileNow; i++)
        {
            ans = Math.Min(ans, MaxStones(suffixSum, Math.Max(maxTileNow, i), curIdx + i, memo));
        }

        memo[curIdx][maxTileNow] = suffixSum[curIdx] - ans;
        return memo[curIdx][maxTileNow];
    }
}