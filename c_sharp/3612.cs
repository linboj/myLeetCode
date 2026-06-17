using System.Text;

public class Solution
{
    public string ProcessStr(string s)
    {
        StringBuilder ans = new();

        foreach (var c in s)
        {
            switch (c)
            {
                case '*':
                    if (ans.Length > 0)
                        ans.Remove(ans.Length - 1, 1);
                    break;
                case '#':
                    ans.Append(ans);
                    break;
                case '%':
                    var chars = ans.ToString().ToCharArray();
                    Array.Reverse(chars);
                    ans = new StringBuilder(new string(chars));
                    break;
                default:
                    ans.Append(c);
                    break;
            }
        }

        return ans.ToString();
    }
}