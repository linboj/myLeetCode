public class Solution
{
    public string[] CreateGrid(int m, int n)
    {
        string[] ans = new string[m];

        ans[0] = new string('.', n);
        char[] chars = new char[n];
        Array.Fill(chars, '#');
        chars[n - 1] = '.';
        var finalStr = new string(chars);
        for (int i = 1; i < m; i++)
        {
            ans[i] = finalStr;
        }

        return ans;
    }
}