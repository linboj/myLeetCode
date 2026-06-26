public class Solution
{
    public long CountMajoritySubarrays(int[] nums, int target)
    {
        int shift = nums.Length + 1;

        int[] cnts = new int[2 * shift + 2];
        long[] prefixSum = new long[2 * shift + 2];

        cnts[shift] = 1;
        prefixSum[shift] = 1;

        long ans = 0;
        int cur = 0;

        foreach (var num in nums)
        {
            cur += num == target ? 1 : -1;
            cnts[shift + cur]++;

            prefixSum[shift + cur] = prefixSum[shift + cur - 1] + cnts[shift + cur];
            ans += prefixSum[shift + cur - 1];
        }

        return ans;
    }
}