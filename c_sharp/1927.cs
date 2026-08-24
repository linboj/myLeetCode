public class Solution
{
    public bool SumGame(string num)
    {
        int n = num.Length;
        int diff = 0, nql = 0, nqr = 0;

        for (int i = 0; i < n / 2; i++)
        {
            char lc = num[i];
            char rc = num[n - 1 - i];

            if (lc == '?')
            {
                nql++;
            }
            else
            {
                diff += lc - '0';
            }

            if (rc == '?')
            {
                nqr++;
            }
            else
            {
                diff -= rc - '0';
            }
        }

        return ((nql + nqr) % 2 == 1) || (diff != (nqr - nql) / 2 * 9);
    }
}