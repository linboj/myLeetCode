using System.Text;

public class Solution
{
    public string MaxSumOfSquares(int num, int sum)
    {
        if (num * 9 < sum) return "";

        StringBuilder sb = new StringBuilder(num);

        int r = sum % 9;
        int p = sum / 9;
        sb.Append('9', p);
        if (p < num)
            sb.Append((char)('0' + r));

        if (p + 1 < num)
            sb.Append('0', num - p - 1);

        return sb.ToString();
    }
}