using MaterialSkin;
using MaterialSkin.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PROG7312POE
{
    public partial class ServiceRequestStatusForm : MaterialForm
    {
        private List<ServiceRequest> serviceRequests;
        private BinarySearchTree bst;
        private AVLTree avl;
        private MinHeap priorityQueue;
        private RedBlackTree rbt;
        private Graph requestGraph;

        public ServiceRequestStatusForm()
        {
            InitializeComponent();
            LoadServiceRequests();
            //Initialize MaterialSkin Manager
            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.DARK;

            //customize color scheme
            materialSkinManager.ColorScheme = new ColorScheme(
                Primary.Green900,        // Dark green as the primary color
                Primary.Green700,        // Slightly lighter dark green
                Primary.Green500,        // Lighter green
                Accent.Lime200,          // Lime green accent color
                TextShade.WHITE          // White text color for contrast
            );

            // Apply styles to the buttons
            materialButton1.BackColor = Color.FromArgb(46, 125, 50);  // Dark green
            materialButton1.ForeColor = Color.White;
            materialButton2.BackColor = Color.FromArgb(46, 125, 50);  // Same dark green
            materialButton2.ForeColor = Color.White;
        }

        private void LoadServiceRequests()
        {
            serviceRequests = new List<ServiceRequest>
            {
                new ServiceRequest { Id = 1, Title = "Street Light Repair", Status = "In Progress" },
                new ServiceRequest { Id = 2, Title = "Pothole Repair", Status = "Completed" },
                new ServiceRequest { Id = 3, Title = "Public Park Maintenance", Status = "Pending" },
                new ServiceRequest { Id = 4, Title = "Sidewalk Replacement", Status = "In Progress" },
                new ServiceRequest { Id = 5, Title = "Tree Trimming", Status = "Completed" }
            };

            bst = new BinarySearchTree();
            avl = new AVLTree();
            priorityQueue = new MinHeap();
            rbt = new RedBlackTree();
            requestGraph = new Graph();

            foreach (var request in serviceRequests)
            {
                bst.Insert(request);
                avl.Insert(request);
                priorityQueue.Insert(request);
                rbt.Insert(request);

                // Add relationships to the graph
                requestGraph.AddEdge(1, 2);  
            }

            PopulateListView();
        }

        private void PopulateListView()
        {
            materialListView1.Items.Clear();
            foreach (var request in serviceRequests)
            {
                ListViewItem item = new ListViewItem(request.Id.ToString());
                item.SubItems.Add(request.Title);
                item.SubItems.Add(request.Status);
                materialListView1.Items.Add(item);
            }
        }
        private void materialButton1_Click(object sender, EventArgs e)
        {
            int searchId;
            if (int.TryParse(materialTextBox1.Text, out searchId))
            {
                ServiceRequest request = bst.Search(searchId);

                if (request != null)
                {
                    materialListView1.Items.Clear();
                    ListViewItem item = new ListViewItem(request.Id.ToString());
                    item.SubItems.Add(request.Title);
                    item.SubItems.Add(request.Status);
                    materialListView1.Items.Add(item);
                }
                else
                {
                    MessageBox.Show("Service Request not found!", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid ID.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void materialButton2_Click(object sender, EventArgs e)
        {
            // Clear the ListView before reloading the service requests
            materialListView1.Items.Clear();

            // Reload the service requests from the Binary Search Tree (or any other structure)
            foreach (var request in serviceRequests)
            {
                ListViewItem item = new ListViewItem(request.Id.ToString());
                item.SubItems.Add(request.Title);
                item.SubItems.Add(request.Status);
                materialListView1.Items.Add(item);
            }
        }

        private void materialButton3_Click(object sender, EventArgs e)
        {
            ServiceRequest priorityRequest = priorityQueue.ExtractMin();
            if (priorityRequest != null)
            {
                materialListView1.Items.Clear();
                ListViewItem item = new ListViewItem(priorityRequest.Id.ToString());
                item.SubItems.Add(priorityRequest.Title);
                item.SubItems.Add(priorityRequest.Status);
                materialListView1.Items.Add(item);
            }
            else
            {
                MessageBox.Show("No service requests available in the priority queue.", "View Priority", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void materialButton4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void materialButton5_Click(object sender, EventArgs e)
        {
            // Traverse graph using DFS and display the result
            List<int> dfsResult = requestGraph.DFS(1);  // Start DFS from node 1
            MessageBox.Show($"DFS Result: {string.Join(", ", dfsResult)}", "Graph Traversal", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void materialButton6_Click(object sender, EventArgs e)
        {
            // Red-Black Tree search example (replace search ID as needed)
            int searchId = 1;  // Example ID to search
            ServiceRequest request = rbt.Search(searchId);
            if (request != null)
            {
                MessageBox.Show($"Red-Black Tree Search Result: ID = {request.Id}, Title = {request.Title}", "RBT Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Service Request not found in Red-Black Tree!", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
