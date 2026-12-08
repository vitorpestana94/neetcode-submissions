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

public class Solution {
    public bool HasCycle(ListNode head)
{
    if (head == null) return false;

    List<ListNode> nodes = [head];

    head = head.next;

    while (head != null)
    {
        if (head == null)
            return false;

        nodes.Add(head);
        
        for (int i = 0; i < nodes.Count - 1; i++)
        {
            if(nodes[i] == head)
                return true;
        }

        head = head.next;
    }

    return false;
}
}
