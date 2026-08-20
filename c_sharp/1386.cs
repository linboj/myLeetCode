public class Solution
{
    private int left = 0b11110000;
    private int mid = 0b11000011;
    private int right = 0b00001111;

    public int MaxNumberOfFamilies(int n, int[][] reservedSeats)
    {
        Dictionary<int, int> seats = new();

        foreach (var s in reservedSeats)
        {
            if (s[1] >= 2 && s[1] <= 9)
            {
                int row = s[0];
                if (!seats.ContainsKey(row))
                    seats[row] = 0;
                seats[row] |= (1 << (s[1] - 2));
            }
        }

        int ans = (n - seats.Count) * 2;

        foreach (var s in seats)
        {
            int seat = s.Value;
            if ((seat | left) == left || (seat | mid) == mid || (seat | right) == right)
                ans++;
        }

        return ans;
    }
}