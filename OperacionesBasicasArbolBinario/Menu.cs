using System;

namespace BinaryTreeProject
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== BINARY SEARCH TREE OPERATIONS ===\n");

            BinarySearchTree bst = new BinarySearchTree();

            // 1. TESTING INSERTION
            // We insert values to create this structure:
            //       50
            //      /  \
            //    30    70
            //   /  \  /  \
            //  20  40 60  80
            int[] values = { 50, 30, 20, 40, 70, 60, 80 };
            Console.WriteLine("Inserting values: " + string.Join(", ", values));
            foreach (var val in values) bst.Insert(val);

            Console.Write("Tree (In-Order): ");
            bst.PrintInOrder(); // Should print sorted: 20 30 40 50 60 70 80

            // 2. TESTING SEARCH
            Console.WriteLine("\n--- Testing Search ---");
            int searchTarget = 40;
            Console.WriteLine($"Is {searchTarget} in the tree? {bst.Search(searchTarget)}");
            Console.WriteLine($"Is 99 in the tree? {bst.Search(99)}");

            // 3. TESTING DELETION
            Console.WriteLine("\n--- Testing Deletion ---");

            // Case A: Delete a Leaf (20)
            Console.WriteLine("Deleting 20 (Leaf node)...");
            bst.Delete(20);
            Console.Write("Result: ");
            bst.PrintInOrder();

            // Case B: Delete node with 1 child (Suppose we insert 90 under 80, then delete 80)
            bst.Insert(90);
            Console.WriteLine("Deleting 80 (Node with 1 child)...");
            bst.Delete(80);
            Console.Write("Result: ");
            bst.PrintInOrder();

            // Case C: Delete node with 2 children (50 - The Root)
            Console.WriteLine("Deleting 50 (Root/Two children)...");
            bst.Delete(50);
            Console.Write("Result: ");
            bst.PrintInOrder();

            Console.WriteLine("\nOperations completed.");
            Console.ReadKey();
        }
    }
}