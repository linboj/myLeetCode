public class Solution
{
    public int NthUglyNumber(int n, int a, int b, int c)
    {
        long lab = LCM(a, b);
        long lac = LCM(a, c);
        long lbc = LCM(b, c);
        long labc = LCM(lab, c);

        long l = 1, r = 2_000_000_000;
        while (l < r)
        {
            long mid = l + (r - l) / 2;
            if (CountUgly(mid, a, b, c, lab, lac, lbc, labc) >= n)
            {
                r = mid;
            }
            else
            {
                l = mid + 1;
            }
        }
        return (int)l;
    }

    private long CountUgly(
        long x, long a, long b, long c, long lab, long lac, long lbc, long labc
    )
    {
        return x / a + x / b + x / c - x / lab - x / lac - x / lbc + x / labc;
    }

    private long LCM(long x, long y)
    {
        return x / GCD(x, y) * y;
    }

    private long GCD(long x, long y)
    {
        while (y != 0)
        {
            (x, y) = (y, x % y);
        }
        return x;
    }
}