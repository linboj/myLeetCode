using System.Text;

public class Solution
{
    public string ResultingString(string s)
    {
        StringBuilder sb = new();

        foreach (var c in s)
        {
            int l = sb.Length;
            if (l > 0 && (Math.Abs(sb[l - 1] - c) == 1 || Math.Abs(sb[l - 1] - c) == 25))
            {
                sb.Remove(l - 1, 1);
            }
            else
            {
                sb.Append(c);
            }
        }

        return sb.ToString();
    }
}