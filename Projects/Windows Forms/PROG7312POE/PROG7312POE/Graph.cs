using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROG7312POE
{
    public class Graph
    {
        private Dictionary<int, List<int>> adjacencyList;

        public Graph()
        {
            adjacencyList = new Dictionary<int, List<int>>();
        }

        public void AddEdge(int request1, int request2)
        {
            if (!adjacencyList.ContainsKey(request1))
                adjacencyList[request1] = new List<int>();

            if (!adjacencyList.ContainsKey(request2))
                adjacencyList[request2] = new List<int>();

            adjacencyList[request1].Add(request2);
            adjacencyList[request2].Add(request1);  // Since it's an undirected graph
        }

        public List<int> DFS(int start)
        {
            var visited = new HashSet<int>();
            var result = new List<int>();
            DFSUtil(start, visited, result);
            return result;
        }

        private void DFSUtil(int node, HashSet<int> visited, List<int> result)
        {
            visited.Add(node);
            result.Add(node);

            foreach (var neighbor in adjacencyList[node])
            {
                if (!visited.Contains(neighbor))
                    DFSUtil(neighbor, visited, result);
            }
        }

        // Implement Prim's Algorithm for Minimum Spanning Tree
        public List<Tuple<int, int>> PrimMST()
        {
            // Basic implementation of Prim's algorithm to generate MST
            return new List<Tuple<int, int>>();
        }
    }
}

