public class Solution
{
    public int MinimumPushes(string word)
    {
        int[] cnts = new int[26];

        foreach (var c in word)
        {
            cnts[c - 'a']++;
        }

        Array.Sort(cnts, (a, b) => b.CompareTo(a));

        int ans = 0;
        for (int i = 0; i < 26; i++)
        {
            ans += cnts[i] * (i / 8 + 1);
        }

        return ans;
    }
}