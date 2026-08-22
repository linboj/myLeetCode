public class Solution
{
    public bool CheckDivisibility(int n)
    {
        int s = 0, p = 1;
        int cur = n;

        while (cur > 0)
        {
            int d = cur % 10;
            s += d;
            p *= d;
            cur /= 10;
        }

        return n % (s + p) == 0;
    }
}