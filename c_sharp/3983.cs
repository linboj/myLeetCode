public class Solution
{
    public bool CanMakeSubsequence(string s, string t)
    {
        int n = s.Length;
        int m = t.Length;
        if (n > m) return false;

        int a = 0, b = 0;

        for (int i = 0; i < m; i++)
        {
            char ch = t[i];
            b = Math.Max(a + 1, b < n && ch == s[b] ? b + 1 : b);

            if (a < n && ch == s[a])
            {
                a++;
            }
        }

        return b >= n;
    }
}