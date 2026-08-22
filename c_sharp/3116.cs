public class Solution
{
    public long FindKthSmallest(int[] coins, int k)
    {
        Array.Sort(coins);
        List<int> newCoins = new();
        foreach (var x in coins)
        {
            bool flag = true;
            foreach (var y in newCoins)
            {
                if (x % y == 0)
                {
                    flag = false;
                    break;
                }
            }

            if (flag) newCoins.Add(x);
        }

        coins = newCoins.ToArray();

        int n = coins.Length;
        int m = 1 << n;
        int[] bitCnt = new int[m];
        long[] lcm = new long[m];
        long l = k;
        long r = (long)coins[0] * k + 1;

        for (int mask = 1; mask < m; mask++)
        {
            bitCnt[mask] = bitCnt[mask >> 1] + (mask & 1);
        }

        lcm[0] = 1;
        for (int mask = 1; mask < m; mask++)
        {
            int preMask = mask & (mask - 1);
            int i = GetTrailingZeroCount(mask);

            long temp = lcm[preMask] / GCD(lcm[preMask], coins[i]);

            if (temp <= r / coins[i])
                lcm[mask] = temp * coins[i];
            else
                lcm[mask] = r + 1;
        }

        while (l < r)
        {
            long x = l + (r - l) / 2;
            if (Count(x, m, lcm, bitCnt) >= k)
                r = x;
            else
                l = x + 1;
        }

        return l;
    }

    private int GetTrailingZeroCount(int mask)
    {
        int cnt = 0;
        while ((mask & 1) == 0)
        {
            cnt++;
            mask >>= 1;
        }
        return cnt;
    }

    private long Count(long x, int m, long[] lcm, int[] bitCnt)
    {
        long ans = 0;
        for (int mask = 1; mask < m; mask++)
        {
            if (lcm[mask] > x)
                continue;

            if ((bitCnt[mask] & 1) == 1)
                ans += x / lcm[mask];
            else
                ans -= x / lcm[mask];
        }

        return ans;
    }

    private long GCD(long a, long b)
    {
        while (b != 0)
        {
            long temp = b;
            b = a % b;
            a = temp;
        }

        return a;
    }
}