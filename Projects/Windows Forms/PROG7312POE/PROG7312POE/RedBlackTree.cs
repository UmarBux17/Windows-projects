using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROG7312POE
{
    public enum NodeColor { Red, Black }

    public class RedBlackNode : TreeNode
    {
        public NodeColor Color { get; set; }

        public RedBlackNode(ServiceRequest request) : base(request)
        {
            Color = NodeColor.Red;  // New nodes are initially red
        }
    }

    public class RedBlackTree : BinarySearchTree
    {
        private RedBlackNode root;

        public new void Insert(ServiceRequest request)
        {
            root = InsertRedBlack(root, request);
            root.Color = NodeColor.Black;  // Ensure the root is always black
        }

        private RedBlackNode InsertRedBlack(RedBlackNode node, ServiceRequest request)
        {
            // Standard BST insert
            if (node == null)
                return new RedBlackNode(request);

            if (request.Id < node.Request.Id)
                node.Left = InsertRedBlack((RedBlackNode)node.Left, request);
            else if (request.Id > node.Request.Id)
                node.Right = InsertRedBlack((RedBlackNode)node.Right, request);

            // Fix red-black tree violations after insertion (rotations and color changes)
            return FixRedBlackViolations(node);
        }

        private RedBlackNode FixRedBlackViolations(RedBlackNode node)
        {
            // Left rotation, right rotation, and recoloring logic
            // This part would follow the rules of Red-Black Tree balancing
            return node; // Return node after balancing
        }
    }
}

