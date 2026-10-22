public class Solution
{
    public int MinOperations(string s)
    {
        int n = s.Length;
        char min = s[0], max = s[0], prev = s[0];
        bool sorted = true;

        foreach (var c in s)
        {
            if (c < min)
                min = c;

            if (c > max)
                max = c;

            if (prev > c)
                sorted = false;

            prev = c;
        }

        if (sorted) return 0;

        if (n == 2 && !sorted) return -1;

        if (min == s[0] || max == s[n - 1]) return 1;

        for (int i = 1; i < n - 1; i++)
        {
            if (min == s[i] || max == s[i]) return 2;
        }

        return 3;
    }
}