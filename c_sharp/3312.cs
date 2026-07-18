public class Solution
{
    public int[] GcdValues(int[] nums, long[] queries)
    {
        int m = 0;
        foreach (var num in nums)
        {
            m = Math.Max(m, num);
        }

        long[] cnt = new long[m + 1];
        foreach (var num in nums)
        {
            cnt[num]++;
        }

        for (int i = 1; i <= m; i++)
        {
            for (int j = i * 2; j <= m; j += i)
            {
                cnt[i] += cnt[j];
            }
        }

        for (int i = 1; i <= m; i++)
        {
            cnt[i] = cnt[i] * (cnt[i] - 1) / 2;
        }

        for (int i = m; i >= 1; i--)
        {
            for (int j = i * 2; j <= m; j += i)
            {
                cnt[i] -= cnt[j];
            }
        }

        for (int i = 1; i <= m; i++)
        {
            cnt[i] += cnt[i - 1];
        }

        int[] ans = new int[queries.Length];

        for (int i = 0; i < ans.Length; i++)
        {
            long q = queries[i] + 1;
            int l = 1, r = m;
            while (l < r)
            {
                int mid = (l + r) / 2;
                if (cnt[mid] >= q)
                    r = mid;
                else
                    l = mid + 1;
            }

            ans[i] = l;
        }

        return ans;
    }
}