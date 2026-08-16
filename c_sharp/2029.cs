public class Solution
{
    public bool StoneGameIX(int[] stones)
    {
        int[] remainders = new int[3];

        foreach (var stone in stones)
        {
            remainders[stone % 3]++;
        }

        if (remainders[0] % 2 == 0)
            return remainders[1] >= 1 && remainders[2] >= 1;

        return Math.Abs(remainders[1] - remainders[2]) > 2;

    }
}