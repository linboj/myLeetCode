public class Solution
{
    public int[] ValidSequence(string word1, string word2)
    {
        int n = word1.Length, m = word2.Length;
        int[] last = new int[m];
        Array.Fill(last, -1);
        int j = m - 1;
        for (int i = n - 1; i >= 0; i--)
        {
            if (j >= 0 && word1[i] == word2[j])
            {
                last[j--] = i;
            }
        }

        int[] ans = new int[m];
        int skip = 0;
        j = 0;
        for (int i = 0; i < n; i++)
        {
            if (j == m) break;
            if (word1[i] == word2[j] ||
            (skip == 0 && (j == m - 1 || i < last[j + 1]))
            )
            {
                skip += (word1[i] == word2[j]) ? 0 : 1;
                ans[j] = i;
                j++;
            }
        }

        return j == m ? ans : new int[0];
    }
}