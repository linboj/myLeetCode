using System.Text;

public class Solution
{
    public string SmallestNumber(string num, long t)
    {
        long tmp = t;
        for (int i = 2; i <= 9; i++)
        {
            while (tmp % i == 0)
            {
                tmp /= i;
            }
        }

        if (tmp > 1) return "-1";

        int n = num.Length;
        long[] rem = new long[n + 1];
        rem[0] = t;
        int pos = n - 1;

        var charNums = num.ToCharArray();
        for (int i = 0; i < n; i++)
        {
            if (charNums[i] == '0')
            {
                pos = i;
                break;
            }
            rem[i + 1] = rem[i] / GCD(rem[i], charNums[i] - '0');
        }

        if (rem[n] == 1) return num;

        for (int i = pos; i >= 0; i--)
        {
            while (++charNums[i] <= '9')
            {
                long tNow = rem[i] / GCD(rem[i], charNums[i] - '0');
                int k = 9;

                for (int j = n - 1; j > i; j--)
                {
                    while (tNow % k != 0)
                    {
                        k--;
                    }
                    tNow /= k;
                    charNums[j] = (char)('0' + k);
                }

                if (tNow == 1)
                {
                    return new string(charNums);
                }
            }
        }

        StringBuilder sb = new();
        long originalT = t;
        for (int i = 9; i > 1; i--)
        {
            while (originalT % i == 0)
            {
                sb.Append((char)('0' + i));
                originalT /= i;
            }
        }

        int padding = Math.Max(n + 1 - sb.Length, 0);
        sb.Append('1', padding);

        char[] charArr = sb.ToString().ToCharArray();
        Array.Reverse(charArr);
        return new string(charArr);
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