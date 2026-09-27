using System.Text;

public class Solution
{
    public string Evaluate(string s, IList<IList<string>> knowledge)
    {
        StringBuilder sb = new();
        Dictionary<string, string> dict = new();

        foreach (var item in knowledge)
        {
            dict.Add(item[0], item[1]);
        }

        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];
            if (c == '(')
            {
                int j = i + 1;
                while (s[j] != ')') j++;

                string key = s.Substring(i + 1, j - i - 1);
                if (dict.TryGetValue(key, out string? value))
                {
                    sb.Append(value);
                }
                else
                {
                    sb.Append('?');
                }
                i = j;
            }
            else
            {
                sb.Append(c);
            }
        }

        return sb.ToString();
    }
}