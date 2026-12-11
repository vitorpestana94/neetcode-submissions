/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */

public class Solution {
public bool IsBalanced(TreeNode root)
{
    if (root == null) 
        return true;

    bool isBalanced = true;

    int leftSubTreeHeight = GetSubTreeHeight(root.left);
    int rightSubTreeHeight = GetSubTreeHeight(root.right);

    int totalHeight = Math.Abs(leftSubTreeHeight - rightSubTreeHeight);

    if (totalHeight > 1)
        isBalanced = false;

    if(!IsBalanced(root.left))
        isBalanced = false;

    if (!IsBalanced(root.right))
        isBalanced = false;

    return isBalanced;
}

private static int GetSubTreeHeight(TreeNode? node)
{
    if (node == null) return 0; 

    int leftSubTreeHeight = GetSubTreeHeight(node.left);
    int rightSubTreeHeight = GetSubTreeHeight(node.right);

    return 1 + Math.Max(rightSubTreeHeight, leftSubTreeHeight);
}
}
