/**
 * Definition for singly-linked list.
 * public class ListNode {
 *     public int val;
 *     public ListNode next;
 *     public ListNode(int val=0, ListNode next=null) {
 *         this.val = val;
 *         this.next = next;
 *     }
 * }
 */
public class Solution
{
    public int[] NodesBetweenCriticalPoints(ListNode head)
    {
        int minDis = int.MaxValue;
        int firstPos = int.MaxValue, pos = -1;
        ListNode prev2 = head, prev = head.next, cur = head.next.next;
        int curIdx = 1;

        while (cur != null)
        {
            if ((prev2.val > prev.val && prev.val < cur.val) || (prev2.val < prev.val && prev.val > cur.val))
            {
                firstPos = Math.Min(firstPos, curIdx);
                if (pos > 0)
                {
                    minDis = Math.Min(minDis, curIdx - pos);
                }

                pos = curIdx;
            }
            curIdx++;
            prev2 = prev;
            prev = cur;
            cur = cur.next;
        }

        if (minDis == int.MaxValue) return [-1, -1];

        return [minDis, pos - firstPos];
    }
}