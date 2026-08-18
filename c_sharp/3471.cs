public class Solution
{
    public int LargestInteger(int[] nums, int k)
    {
        int n = nums.Length;

        if (k == n)
        {
            int max = 0;
            foreach (var num in nums)
            {
                max = Math.Max(max, num);
            }

            return max;
        }

        int[] cnts = new int[51];
        foreach (var num in nums)
        {
            cnts[num]++;
        }

        if (k == 1)
        {
            for (int i = 50; i >= 0; i--)
            {
                if (cnts[i] == 1) return i;
            }

            return -1;
        }

        int ans = -1;
        if (cnts[nums[0]] == 1)
            ans = Math.Max(ans, nums[0]);

        if (cnts[nums[n - 1]] == 1)
            ans = Math.Max(ans, nums[n - 1]);


        return ans;
    }
}