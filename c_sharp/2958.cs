public class Solution
{
    public int MaxSubarrayLength(int[] nums, int k)
    {
        int n = nums.Length;
        int ans = Math.Min(k, n);
        int l = 0, r = 0;
        Dictionary<int, int> cnts = new();

        while (r < n)
        {
            int num = nums[r];
            if (!cnts.ContainsKey(num))
                cnts[num] = 0;
            cnts[num]++;

            while (cnts[num] > k)
            {
                cnts[nums[l]]--;
                l++;
            }

            ans = Math.Max(ans, r - l + 1);
            r++;
        }

        return ans;
    }
}

public class Solution2
{
    public int MaxSubarrayLength(int[] nums, int k)
    {
        int n = nums.Length;
        int l = 0, exceeds = 0;
        Dictionary<int, int> cnts = new();

        for (int r = 0; r < n; r++)
        {
            int num = nums[r];
            if (!cnts.ContainsKey(num))
                cnts[num] = 0;
            cnts[num]++;

            if (cnts[num] == k + 1)
                exceeds++;

            if (exceeds > 0)
            {
                cnts[nums[l]]--;

                if (cnts[nums[l]] == k)
                    exceeds--;

                l++;
            }
        }

        return n - l;
    }
}