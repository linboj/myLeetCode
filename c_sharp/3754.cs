public class Solution
{
    public long SumAndMultiply(int n)
    {
        long sum = 0;
        long merge = 0;
        long f = 1;

        while (n > 0)
        {
            int d = n % 10;
            n /= 10;
            sum += d;
            if (d > 0)
            {
                merge = d * f + merge;
                f *= 10;
            }
        }

        return sum * merge;
    }
}