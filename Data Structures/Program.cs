using System;

namespace Data_Structures
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BinarySearchTree bst = new BinarySearchTree();
            bst.Insert(10);
            bst.Insert(5);
            bst.Insert(15);
            bst.Insert(9);
            bst.Insert(3);
            bst.Insert(7);
            bst.Insert(12);
            bst.Insert(18);

            Console.WriteLine("In-Order Traversal of BST:");
            bst.InOrderTraversal(bst.root);
            Console.WriteLine();
            Console.WriteLine("Pre-Order Traversal of BST:");
            bst.PreOrderTraversal(bst.root);
            Console.WriteLine();
            Console.WriteLine("Post-Order Traversal of BST:");
            bst.PostOrderTraversal(bst.root);
            Console.WriteLine();
            Console.WriteLine("Search");

            Console.WriteLine("Enter a number to search in the BST:");
            string input = Console.ReadLine();
            int searchValue = int.Parse(input);
            bool found = bst.Search(searchValue);
            if (found)
            {
                Console.WriteLine($"Number {searchValue} found in the BST.");
            }
            else
            {
                Console.WriteLine($"Number {searchValue} not found in the BST.");
            }
        }
    }
}
