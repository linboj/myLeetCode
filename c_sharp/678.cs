public class Solution
{
    public bool CheckValidString(string s)
    {
        int n = s.Length;
        int open = 0, close = 0;

        for (int i = 0; i < n; i++)
        {
            if (s[i] == ')')
                open--;
            else
                open++;

            if (s[n - 1 - i] == '(')
                close--;
            else
                close++;

            if (open < 0 || close < 0) return false;
        }

        return true;
    }
}