using System.Text;

public class Solution
{
    public string SmallestPalindrome(string s)
    {
        int n = s.Length;
        int[] cnts = new int[26];

        foreach (var c in s)
        {
            cnts[c - 'a']++;
        }

        int odd = -1;
        StringBuilder sb = new();
        for (int i = 0; i < 26; i++)
        {
            int cnt = cnts[i];
            if (cnt % 2 == 1)
            {
                odd = i;
                cnt--;
            }
            cnt /= 2;
            sb.Append((char)(i + 'a'), cnt);
        }

        char[] reverse = sb.ToString().ToCharArray();
        Array.Reverse(reverse);

        if (odd >= 0)
        {
            sb.Append((char)(odd + 'a'));
        }

        sb.Append(reverse);

        return sb.ToString();
    }
}