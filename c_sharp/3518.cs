using System.Text;

public class Solution
{
    public string SmallestPalindrome(string s, int k)
    {
        int n = s.Length / 2;
        int[] cnts = new int[26];

        for (int i = 0; i < n; i++)
        {
            cnts[s[i] - 'a']++;
        }

        StringBuilder sb = new();
        long startIdx = 1;

        for (int pos = 0; pos < n; pos++)
        {
            for (int i = 0; i < 26; i++)
            {
                if (cnts[i] == 0) continue;

                cnts[i]--;

                long ways = P(cnts, n - pos - 1, k);
                if (startIdx + ways > k)
                {
                    sb.Append((char)(i + 'a'));
                    break;
                }

                cnts[i]++;
                startIdx += ways;
            }
        }

        if (sb.Length < n) return "";

        if (s.Length % 2 != 0)
        {
            sb.Append(s[n]);
        }

        for (int i = n - 1; i >= 0; i--)
        {
            sb.Append(sb[i]);
        }

        return sb.ToString();
    }

    private long C(long n, long m, long k)
    {
        long ans = 1;
        m = Math.Min(m, n - m);

        for (long i = 1; i <= m; i++)
        {
            ans = ans * (n - i + 1) / i;
            if (ans > k)
            {
                return k + 1;
            }
        }

        return ans;
    }

    private long P(int[] cnts, int rem, long k)
    {
        long ways = 1;
        for (int i = 0; i < 26; i++)
        {
            if (cnts[i] == 0) continue;

            ways *= C(rem, cnts[i], k);
            if (ways > k) break;
            rem -= cnts[i];
        }

        return ways;
    }
}