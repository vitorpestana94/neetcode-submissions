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
   public int DiameterOfBinaryTree(TreeNode root)
   {
       int maxDiameter = 0;

       CalculateTreeHeight(root, ref maxDiameter);

       return maxDiameter;
   }

   private static int CalculateTreeHeight(TreeNode? node, ref int maxDiameter)
   {
       if (node == null) return 0;
       
       int leftSubTreeHeight = CalculateTreeHeight(node.left, ref maxDiameter);
       int rightSubTreeHeight = CalculateTreeHeight(node.right, ref maxDiameter);

       maxDiameter = Math.Max(maxDiameter, leftSubTreeHeight + rightSubTreeHeight);

       return 1 + Math.Max(rightSubTreeHeight, leftSubTreeHeight);
   }
}
