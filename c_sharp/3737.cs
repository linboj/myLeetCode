public class Solution
{
    public int CountMajoritySubarrays(int[] nums, int target)
    {
        int shift = nums.Length + 1;

        int[] cnts = new int[2 * shift + 2];
        int[] prefixSum = new int[2 * shift + 2];

        cnts[shift] = 1;
        prefixSum[shift] = 1;

        int ans = 0;
        int cur = 0;
        foreach (var num in nums)
        {
            cur += num == target ? 1 : -1;
            cnts[shift + cur]++;

            prefixSum[cur + shift] = cnts[cur + shift] + prefixSum[cur + shift - 1];
            ans += prefixSum[cur + shift - 1];
        }

        return ans;
    }
}