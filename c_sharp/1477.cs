public class Solution
{
    public int MinSumOfLengths(int[] arr, int target)
    {
        int n = arr.Length;
        int ans = n + 1, sum = 0, l = 0;
        int[] dp = new int[n + 1];
        Array.Fill(dp, n);

        for (int r = 0; r < n; r++)
        {
            sum += arr[r];
            while (sum > target) sum -= arr[l++];

            dp[r + 1] = dp[r];
            if (sum == target)
            {
                int len = r - l + 1;
                ans = Math.Min(ans, len + dp[l]);
                dp[r + 1] = Math.Min(dp[r], len);
            }
        }

        return ans == n + 1 ? -1 : ans;
    }
}

public class Solution2
{
    public int MinSumOfLengths(int[] arr, int target)
    {
        int n = arr.Length;
        int ans = -1, sum = 0, l = 0, minLen = int.MaxValue;
        Queue<(int end, int len)> q = new();
        (int end, int len) best = (0, 0);

        for (int r = 0; r < n; r++)
        {
            sum += arr[r];
            while (sum > target) sum -= arr[l++];

            if (sum == target)
            {
                int len = r - l + 1;

                if (len < minLen)
                {
                    q.Enqueue((r, len));
                    minLen = len;
                }

                while (q.Count > 0 && q.Peek().end < l)
                {
                    best = q.Dequeue();
                }

                if (best.len > 0 && (ans < 0 || best.len + len < ans))
                {
                    ans = best.len + len;
                }
            }
        }

        return ans;
    }
}