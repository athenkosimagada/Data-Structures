using System;

namespace Data_Structures
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BinarySearchTree bst = new BinarySearchTree();
            bst.Insert(5);
            bst.Insert(3);
            bst.Insert(7);
            bst.Insert(2);
            bst.Insert(4);
            bst.Insert(6);
            bst.Insert(8);
            Console.WriteLine("In-order traversal of the BST:");
            bst.InOrderDisplay(bst.root);

            Console.WriteLine("\nSearching for 4: " + (bst.Search(4) ? "Found" : "Not Found"));
            Console.WriteLine("Searching for 10: " + (bst.Search(10) ? "Found" : "Not Found"));

            Console.WriteLine("\nDeleting 3: " + (bst.Remove(3) ? "Deleted" : "Not Found"));
            Console.WriteLine("In-order traversal after deletion:");
            bst.InOrderDisplay(bst.root);
        }
    }
}
