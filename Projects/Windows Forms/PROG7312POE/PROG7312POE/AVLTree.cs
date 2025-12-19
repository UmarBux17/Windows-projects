using Microsoft.Graph.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROG7312POE
{
    public class AVLNode : TreeNode
    {
        public int Height { get; set; }

        public AVLNode(ServiceRequest request) : base(request)
        {
            Height = 1; // New node starts at height 1
        }
    }

    public class AVLTree : BinarySearchTree
    {
        // Declare root as an AVLNode, so no type casting is needed
        private AVLNode root;

        public new void Insert(ServiceRequest request)
        {
            root = InsertAVL(root, request);
        }

        private AVLNode InsertAVL(AVLNode node, ServiceRequest request)
        {
            // Standard BST insert
            if (node == null)
                return new AVLNode(request);

            if (request.Id < node.Request.Id)
                node.Left = InsertAVL((AVLNode)node.Left, request);
            else if (request.Id > node.Request.Id)
                node.Right = InsertAVL((AVLNode)node.Right, request);

            // Update height of the node
            node.Height = 1 + Math.Max(GetHeight((AVLNode)node.Left), GetHeight((AVLNode)node.Right));

            // Get balance factor and rotate if needed
            int balance = GetBalance(node);

            // Left Left Case
            if (balance > 1 && request.Id < ((AVLNode)node.Left).Request.Id)
                return RightRotate(node);

            // Right Right Case
            if (balance < -1 && request.Id > ((AVLNode)node.Right).Request.Id)
                return LeftRotate(node);

            // Left Right Case
            if (balance > 1 && request.Id > ((AVLNode)node.Left).Request.Id)
            {
                node.Left = LeftRotate((AVLNode)node.Left);
                return RightRotate(node);
            }

            // Right Left Case
            if (balance < -1 && request.Id < ((AVLNode)node.Right).Request.Id)
            {
                node.Right = RightRotate((AVLNode)node.Right);
                return LeftRotate(node);
            }

            return node; // Return unchanged node pointer
        }

        // Helper functions for AVL Tree
        private int GetHeight(AVLNode node) => node == null ? 0 : node.Height;

        private int GetBalance(AVLNode node) => node == null ? 0 : GetHeight((AVLNode)node.Left) - GetHeight((AVLNode)node.Right);

        private AVLNode RightRotate(AVLNode y)
        {
            AVLNode x = (AVLNode)y.Left;
            AVLNode T2 = (AVLNode)x.Right;

            // Perform rotation
            x.Right = y;
            y.Left = T2;

            // Update heights
            y.Height = Math.Max(GetHeight((AVLNode)y.Left), GetHeight((AVLNode)y.Right)) + 1;
            x.Height = Math.Max(GetHeight((AVLNode)x.Left), GetHeight((AVLNode)x.Right)) + 1;

            // Return new root
            return x;
        }

        private AVLNode LeftRotate(AVLNode x)
        {
            AVLNode y = (AVLNode)x.Right;
            AVLNode T2 = (AVLNode)y.Left;

            // Perform rotation
            y.Left = x;
            x.Right = T2;

            // Update heights
            x.Height = Math.Max(GetHeight((AVLNode)x.Left), GetHeight((AVLNode)x.Right)) + 1;
            y.Height = Math.Max(GetHeight((AVLNode)y.Left), GetHeight((AVLNode)y.Right)) + 1;

            // Return new root
            return y;
        }
    }
}
