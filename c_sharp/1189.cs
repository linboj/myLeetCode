public class Solution
{
    public int MaxNumberOfBalloons(string text)
    {
        int[] cnts = new int[26];

        foreach (var c in text)
        {
            cnts[c - 'a']++;
        }

        int ans = text.Length;

        ans = Math.Min(ans, cnts['b' - 'a']);
        ans = Math.Min(ans, cnts['a' - 'a']);
        ans = Math.Min(ans, cnts['l' - 'a'] / 2);
        ans = Math.Min(ans, cnts['o' - 'a'] / 2);
        ans = Math.Min(ans, cnts['n' - 'a']);

        return ans;
    }
}