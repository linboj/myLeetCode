public class Solution
{
    public int TotalNumbers(int[] digits)
    {
        int[] freq = new int[10];
        int ans = 0;

        foreach (var digit in digits)
        {
            freq[digit]++;
        }

        for (int i = 1; i <= 9; i++)
        {
            for (int j = 0; j <= 9; j++)
            {
                for (int k = 0; k < 9; k += 2)
                {
                    freq[i]--;
                    freq[j]--;
                    freq[k]--;

                    if (freq[i] >= 0 && freq[j] >= 0 && freq[k] >= 0) ans++;

                    freq[i]++;
                    freq[j]++;
                    freq[k]++;
                }
            }
        }
        return ans;
    }
}