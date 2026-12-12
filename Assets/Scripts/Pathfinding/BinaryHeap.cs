using System;
using System.Collections.Generic;

namespace GameAI.Pathfinding
{
    /// <summary>Min-heap used as the A* open list. O(log n) push and pop.</summary>
    public class BinaryHeap<T> where T : IComparable<T>
    {
        readonly List<T> data = new List<T>();

        public int Count => data.Count;

        public void Clear() => data.Clear();

        public void Push(T item)
        {
            data.Add(item);
            int i = data.Count - 1;
            while (i > 0)
            {
                int parent = (i - 1) / 2;
                if (data[i].CompareTo(data[parent]) >= 0) break;
                (data[i], data[parent]) = (data[parent], data[i]);
                i = parent;
            }
        }

        public T Pop()
        {
            if (data.Count == 0) throw new InvalidOperationException("Heap is empty");

            T root = data[0];
            int last = data.Count - 1;
            data[0] = data[last];
            data.RemoveAt(last);

            int i = 0;
            while (true)
            {
                int l = i * 2 + 1, r = l + 1, best = i;
                if (l < data.Count && data[l].CompareTo(data[best]) < 0) best = l;
                if (r < data.Count && data[r].CompareTo(data[best]) < 0) best = r;
                if (best == i) break;
                (data[i], data[best]) = (data[best], data[i]);
                i = best;
            }
            return root;
        }
    }
}
