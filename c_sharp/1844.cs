using System.Text;

public class Solution
{
    public string ReplaceDigits(string s)
    {
        int n = s.Length;
        StringBuilder sb = new(n);
        char prev = 'a';

        for (int i = 0; i < n; i++)
        {
            if (i % 2 == 0)
            {
                sb.Append(s[i]);
                prev = s[i];
                continue;
            }

            int shift = s[i] - '0';
            sb.Append((char)(prev + shift));
        }

        return sb.ToString();
    }
}