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

     int totalHeight = GetSubTreeHeight(root);

     if (totalHeight < 0)
         isBalanced = false;

     return isBalanced;
 }


 private static int GetSubTreeHeight(TreeNode? node)
 {
     if (node == null) return 0; 

     int leftSubTreeHeight = GetSubTreeHeight(node.left);
     int rightSubTreeHeight = GetSubTreeHeight(node.right);

     if (leftSubTreeHeight < 0 || rightSubTreeHeight < 0) return -1;

     if (Math.Abs(leftSubTreeHeight - rightSubTreeHeight) > 1)
         return -1;

     return 1 + Math.Max(rightSubTreeHeight, leftSubTreeHeight);
 }
}
