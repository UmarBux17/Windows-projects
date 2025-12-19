using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROG7312POE
{
    using System.Collections.Generic;

    public class MinHeap
    {
        private List<ServiceRequest> heap;

        public MinHeap()
        {
            heap = new List<ServiceRequest>();
        }

        // Insert new service request into the heap
        public void Insert(ServiceRequest request)
        {
            heap.Add(request);
            HeapifyUp(heap.Count - 1);
        }

        // Extract minimum element (the request with the smallest ID)
        public ServiceRequest ExtractMin()
        {
            if (heap.Count == 0) return null;

            ServiceRequest min = heap[0];
            heap[0] = heap[heap.Count - 1];
            heap.RemoveAt(heap.Count - 1);
            HeapifyDown(0);

            return min;
        }

        private void HeapifyUp(int index)
        {
            while (index > 0)
            {
                int parentIndex = (index - 1) / 2;

                // Compare by priority (status first, then ID if equal priority)
                if (CompareRequests(heap[index], heap[parentIndex]) < 0)
                {
                    Swap(index, parentIndex);
                    index = parentIndex;
                }
                else
                {
                    break;
                }
            }
        }

        private void HeapifyDown(int index)
        {
            int lastIndex = heap.Count - 1;
            while (index <= lastIndex)
            {
                int leftChildIndex = 2 * index + 1;
                int rightChildIndex = 2 * index + 2;
                int smallestIndex = index;

                if (leftChildIndex <= lastIndex && CompareRequests(heap[leftChildIndex], heap[smallestIndex]) < 0)
                    smallestIndex = leftChildIndex;
                if (rightChildIndex <= lastIndex && CompareRequests(heap[rightChildIndex], heap[smallestIndex]) < 0)
                    smallestIndex = rightChildIndex;

                if (smallestIndex == index) break;

                Swap(index, smallestIndex);
                index = smallestIndex;
            }
        }

        private int CompareRequests(ServiceRequest a, ServiceRequest b)
        {
            int priorityA = a.GetPriority();
            int priorityB = b.GetPriority();

            if (priorityA != priorityB)
            {
                return priorityA - priorityB; // Lower priority value means higher priority
            }

            // If both have the same priority, compare by ID
            return a.Id - b.Id;
        }



        private void Swap(int i, int j)
        {
            ServiceRequest temp = heap[i];
            heap[i] = heap[j];
            heap[j] = temp;
        }
    }

}
