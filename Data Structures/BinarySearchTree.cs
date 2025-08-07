using System;

namespace Data_Structures
{
    public class BinarySearchTree
    {
        public Node root;

        public void Insert(int data)
        {
            Node newNode = new Node(data);
            if (root == null)
            {
                root = newNode;
                return;
            }

            Node cur = root;
            while (true)
            {
                if (data <= cur.data)
                {
                    if (cur.left == null)
                    {
                        cur.left = newNode;
                        return;
                    }
                    cur = cur.left;
                }
                else
                {
                    if (cur.right == null)
                    {
                        cur.right = newNode;
                        return;
                    }
                    cur = cur.right;
                }
            }
        }

        public bool Search(int data)
        {
            Node cur = root;
            while (cur != null)
            {
                if(data == cur.data) return true;
                if (data < cur.data) cur = cur.left;
                else cur = cur.right;
            }
            return false;
        }

        public bool Remove(int data)
        {
            Node parent = null;
            Node cur = root;

            while (cur != null && cur.data != data)
            {
                parent = cur;
                cur = (data < cur.data) ? cur.left : cur.right;
            }

            if (cur == null) return false;

            // Case 1: No children

            if (cur.left == null && cur.right == null)
            {
                if (parent == null) root = null;
                else if (parent.left == cur) parent.left = null;
                else parent.right = null;
            }
            // Case 2: One child (right only)
            else if (cur.left == null)
            {
                if (parent == null) root = cur.right;
                else if (parent.left == cur) parent.left = cur.right;
                else parent.right = cur.right;
            }
            // Case 3: One child (left only)
            else if (cur.right == null)
            {
                if (parent == null) root = cur.left;
                else if (parent.left == cur) parent.left = cur.left;
                else parent.right = cur.left;
            }
            // Case 4: Two children
            else
            {
                Node successorParent = cur;
                Node successor = cur.right;

                while (successor.left != null)
                {
                    successorParent = successor;
                    successor = successor.left;
                }

                cur.data = successor.data; // replace current with successor value

                // Now remove the successor
                if (successorParent.left == successor)
                    successorParent.left = successor.right;
                else
                    successorParent.right = successor.right;
            }

            return true;
        }

        private int FindMin(Node node)
        {
            while (node.left != null)
            {
                node = node.left;
            }
            return node.data;
        }

        public void InOrderDisplay(Node node)
        {
            if (node == null) return;
            InOrderDisplay(node.left);
            Console.Write(node.data + " ");
            InOrderDisplay(node.right);
        }
    }
}
