public class Solution
{
    public int SmallestNumber(int n, int t)
    {
        while (!Check(n, t))
        {
            n++;
        }

        return n;
    }

    private bool Check(int n, int t)
    {
        int p = 1;
        while (n > 0)
        {
            p *= n % 10;
            n /= 10;
        }

        return p % t == 0;
    }
}