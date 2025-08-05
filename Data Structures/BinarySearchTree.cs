using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Structures
{
    public class TreeNode
    {
        public int data { get; set; }
        public TreeNode left { get; set; }
        public TreeNode right { get; set; }
        public TreeNode(int data)
        {
            this.data = data;
            this.left = null;
            this.right = null;
        }
    }
    public class BinarySearchTree
    {
        public TreeNode root = null;

        public void Insert(int data)
        {
            TreeNode newNode = new TreeNode(data);
            if (root == null)
            {
                root = newNode;
                return;
            }
            TreeNode current = root;
            while (true)
            {
                if(data == current.data)
                {
                    throw new Exception($"The tree cannot have dupplicates of number {data}");
                }

                if(data < current.data)
                {
                    if(current.left == null)
                    {
                        current.left = newNode;
                        return;
                    }
                    current = current.left;
                }
                else
                {
                    if(current.right == null)
                    {
                        current.right = newNode;
                        return;
                    }
                    current = current.right;
                }
            }
        }

        public bool Search(int data)
        {
            TreeNode current = root;
            while (current != null)
            {
                if (data == current.data)
                {
                    return true;
                }
                else if (data < current.data)
                {
                    current = current.left;
                }
                else
                {
                    current = current.right;
                }
            }
            return false;
        }

        public void InOrderTraversal(TreeNode node)
        {
            if (node == null) return;
            InOrderTraversal(node.left);
            Console.Write(node.data + " ");
            InOrderTraversal(node.right);
        }

        public void PreOrderTraversal(TreeNode node)
        {
            if (node == null) return;
            Console.Write(node.data + " ");
            PreOrderTraversal(node.left);
            PreOrderTraversal(node.right);
        }

        public void PostOrderTraversal(TreeNode node)
        {
            if (node == null) return;
            PostOrderTraversal(node.left);
            PostOrderTraversal(node.right);
            Console.Write(node.data + " ");
        }
    }
}
