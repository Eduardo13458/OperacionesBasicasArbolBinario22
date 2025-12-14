using System;

namespace BinaryTreeProject
{
    // 1. Node Class: Represents a single unit in the tree
    public class TreeNode
    {
        public int Value { get; set; }
        public TreeNode Left { get; set; }
        public TreeNode Right { get; set; }

        public TreeNode(int value)
        {
            Value = value;
            Left = null;
            Right = null;
        }
    }

    // 2. Tree Class: Manages the operations
    public class BinarySearchTree
    {
        public TreeNode Root { get; private set; }

        // ============================
        // OPERATION 1: INSERTION
        // ============================
        public void Insert(int value)
        {
            Root = InsertRecursive(Root, value);
        }

        private TreeNode InsertRecursive(TreeNode current, int value)
        {
            // Base case: We reached a leaf or empty tree -> Create node
            if (current == null)
            {
                return new TreeNode(value);
            }

            // Recursive decisions
            if (value < current.Value)
            {
                current.Left = InsertRecursive(current.Left, value);
            }
            else if (value > current.Value)
            {
                current.Right = InsertRecursive(current.Right, value);
            }

            return current; // Return the unchanged node pointer
        }

        // ============================
        // OPERATION 2: SEARCH
        // ============================
        public bool Search(int value)
        {
            return SearchRecursive(Root, value);
        }

        private bool SearchRecursive(TreeNode current, int value)
        {
            if (current == null) return false; // Not found
            if (current.Value == value) return true; // Found

            return value < current.Value
                ? SearchRecursive(current.Left, value)
                : SearchRecursive(current.Right, value);
        }

        // ============================
        // OPERATION 3: DELETION
        // ============================
        public void Delete(int value)
        {
            Root = DeleteRecursive(Root, value);
        }

        private TreeNode DeleteRecursive(TreeNode current, int value)
        {
            if (current == null) return null;

            // 1. Find the node to delete
            if (value < current.Value)
            {
                current.Left = DeleteRecursive(current.Left, value);
            }
            else if (value > current.Value)
            {
                current.Right = DeleteRecursive(current.Right, value);
            }
            else
            {
                // 2. Node found! Now handle the 3 cases:

                // Case A: Node has no children (Leaf)
                if (current.Left == null && current.Right == null)
                {
                    return null;
                }

                // Case B: Node has one child
                if (current.Left == null) return current.Right;
                if (current.Right == null) return current.Left;

                // Case C: Node has two children
                // Strategy: Find the smallest value in the Right Subtree (In-Order Successor)
                int smallestValue = GetSmallestValue(current.Right);

                // Replace current value with that smallest value
                current.Value = smallestValue;

                // Delete the duplicate node from the right subtree
                current.Right = DeleteRecursive(current.Right, smallestValue);
            }

            return current;
        }

        // Helper method for Deletion (Finds min value in a subtree)
        private int GetSmallestValue(TreeNode node)
        {
            int minValue = node.Value;
            while (node.Left != null)
            {
                minValue = node.Left.Value;
                node = node.Left;
            }
            return minValue;
        }

        // ============================
        // HELPER: PRINT TREE (In-Order)
        // ============================
        public void PrintInOrder()
        {
            PrintInOrderRecursive(Root);
            Console.WriteLine();
        }

        private void PrintInOrderRecursive(TreeNode node)
        {
            if (node != null)
            {
                PrintInOrderRecursive(node.Left);
                Console.Write(node.Value + " ");
                PrintInOrderRecursive(node.Right);
            }
        }
    }
}