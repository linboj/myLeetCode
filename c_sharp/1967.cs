public class Solution
{
    public int NumOfStrings(string[] patterns, string word)
    {
        int ans = 0;

        foreach (var pattern in patterns)
        {
            ans += word.Contains(pattern) ? 1 : 0;
        }

        return ans;
    }
}