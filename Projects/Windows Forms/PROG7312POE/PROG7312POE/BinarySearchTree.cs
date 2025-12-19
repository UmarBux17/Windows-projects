using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROG7312POE
{
    public class TreeNode
    {
        public ServiceRequest Request { get; set; } // Service request associated with this node
        public TreeNode Left { get; set; }          // Left child
        public TreeNode Right { get; set; }         // Right child

        public TreeNode(ServiceRequest request)
        {
            Request = request;
            Left = null;
            Right = null;
        }
    }

    public class BinarySearchTree
    {
        private TreeNode root;

        // Insert service request
        public void Insert(ServiceRequest request)
        {
            root = InsertRec(root, request);
        }

        private TreeNode InsertRec(TreeNode root, ServiceRequest request)
        {
            if (root == null) // If tree is empty, create a new node
                return new TreeNode(request);

            // Recur down the tree based on request ID
            if (request.Id < root.Request.Id)
                root.Left = InsertRec(root.Left, request);
            else if (request.Id > root.Request.Id)
                root.Right = InsertRec(root.Right, request);

            return root; // Return unchanged root pointer
        }

        // Search for a service request by ID
        public ServiceRequest Search(int id)
        {
            return SearchRec(root, id);
        }

        private ServiceRequest SearchRec(TreeNode node, int id)
        {
            if (node == null || node.Request.Id == id)
                return node?.Request;  // Return the service request if found

            if (id < node.Request.Id)
                return SearchRec(node.Left, id);  // Search in the left subtree
            else
                return SearchRec(node.Right, id);  // Search in the right subtree
        }

    }

}
