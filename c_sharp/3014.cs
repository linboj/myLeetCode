public class Solution
{
    public int MinimumPushes(string word)
    {
        int n = word.Length;
        int k = n / 8;
        return (k + 1) * (4 * k + (n % 8));
    }
}