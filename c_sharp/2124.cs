public class Solution
{
    public bool CheckString(string s)
    {
        int prev = 'c';

        foreach (var c in s)
        {
            if (prev == 'b' && c == 'a')
                return false;

            prev = c;
        }
        return true;
    }
}