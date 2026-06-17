public class Solution
{
    public char ProcessStr(string s, long k)
    {
        long finalLen = 0;

        foreach (var c in s)
        {
            switch (c)
            {
                case '*':
                    finalLen = Math.Max(0, finalLen - 1);
                    break;
                case '#':
                    finalLen *= 2;
                    break;
                case '%':
                    break;
                default:
                    finalLen++;
                    break;
            }
        }

        if (k >= finalLen) return '.';

        for (int i = s.Length - 1; i >= 0; i--)
        {
            char c = s[i];
            switch (c)
            {
                case '*':
                    finalLen++;
                    break;
                case '#':
                    if (k + 1 > (finalLen + 1) / 2)
                        k -= finalLen / 2;

                    finalLen = (finalLen + 1) / 2;
                    break;
                case '%':
                    k = finalLen - k - 1;
                    break;
                default:
                    if (k + 1 == finalLen)
                        return c;

                    finalLen--;
                    break;
            }
        }
        return '.';
    }
}