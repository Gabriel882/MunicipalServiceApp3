using MunicipalServiceApp3;
using System;
using System.Collections.Generic;

namespace MunicipalServiceApp3
{
	public class ServiceRequestMaxHeap
	{
		private List<ServiceRequest> heap;

		public ServiceRequestMaxHeap()
		{
			heap = new List<ServiceRequest>();
		}

		private void MaxHeapify(int index)
		{
			int left = 2 * index + 1;
			int right = 2 * index + 2;
			int largest = index;

			if (left < heap.Count && Compare(heap[left], heap[largest]) > 0)
				largest = left;

			if (right < heap.Count && Compare(heap[right], heap[largest]) > 0)
				largest = right;

			if (largest != index)
			{
				Swap(index, largest);
				MaxHeapify(largest);
			}
		}

		public void Insert(ServiceRequest request)
		{
			heap.Add(request);
			int current = heap.Count - 1;

			while (current > 0 && Compare(heap[current], heap[(current - 1) / 2]) > 0)
			{
				Swap(current, (current - 1) / 2);
				current = (current - 1) / 2;
			}
		}

		public ServiceRequest ExtractMax()
		{
			if (heap.Count == 0) return null;

			ServiceRequest max = heap[0];
			heap[0] = heap[heap.Count - 1];
			heap.RemoveAt(heap.Count - 1);
			MaxHeapify(0);
			return max;
		}

		private int Compare(ServiceRequest a, ServiceRequest b)
		{
			var statusOrder = new Dictionary<string, int>
			{
				{ "Completed", 1 },
				{ "Pending", 2 },
				{ "In Progress", 3 }
			};

			return statusOrder[a.Status] - statusOrder[b.Status];
		}

		private void Swap(int i, int j)
		{
			ServiceRequest temp = heap[i];
			heap[i] = heap[j];
			heap[j] = temp;
		}
	}
}
