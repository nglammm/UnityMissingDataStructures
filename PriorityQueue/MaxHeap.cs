using System;

namespace General.DataStructures.PriorityQueue
{
    public class MaxHeap<T> : IEquatable<MaxHeap<T>> where T : IComparable<T>
    {
        // the first element (at index 0) is not considered.
        // at any point index i (1 indexed)
        // parent = floor(i / 2)
        // childLeft = i * 2
        // childRight = i * 2 + 1
        private T[] _array;

        private int _heapEndIndex = 0; // first element will increase to 1
        private int _desiredCapacity;

        public int Count
        {
            get
            {
                return _heapEndIndex;
            }
        }

        internal T[] TreeArray
        {
            get 
            {
                return _array;
            }
        }

        public MaxHeap(int capacity = 2)
        {
            _desiredCapacity = capacity;

            _array = new T[capacity + 1];
        }

        public void Push(T x)
        {
            int currentIndex = _heapEndIndex + 1;
            if (_array.Length == currentIndex) 
            {
                ExpandArray();
            }

            // put it in the end
            _array[currentIndex] = x;
            _heapEndIndex++;

            HeapifyUp();
        }

        public T Peek()
        {
            if (Count == 0) throw new("Heap is empty.");
        
            return _array[1];
        }

        public T Pop()
        {
            T popVal = Peek();

            // if this still runs, meaning the heap is not empty
            int popValIndex = 1;

            // swap with the end of array to the start
            Swap(popValIndex, _heapEndIndex);

            _heapEndIndex--;
            if (_heapEndIndex * 2 < _array.Length // only 50% of array is full
            && IsPowerOfTwo(_heapEndIndex)) 
            {
                ShrinkArray();
            }

            HeapifyDownFromIndex(1); // from the root

            return popVal;
        }

        public void Heapify(T[] array)
        {
            if (Count > 0) throw new("Heap already existed, can not heapify.");

            // copy data
            _array = new T[array.Length + 1];
            _heapEndIndex = array.Length;

            for (int i = 0; i < array.Length; i++)
            {
                _array[i + 1] = array[i];
            }

            // discard all the last nodes, aka
            // start from the least possible parent.
            for (int i = _heapEndIndex / 2; i >= 1; i--)
            {
                HeapifyDownFromIndex(i);
            }
        }

        #region Internal heap operations
        private void HeapifyUp()
        {
            T myVal = _array[_heapEndIndex];
            int myIndex = _heapEndIndex;

            while (myIndex > 1)
            {
                // compare with parent
                int myParentIndex = GetParentIndex(myIndex);
                if (_array[myParentIndex].CompareTo(myVal) >= 0) break;

                Swap(myIndex, myParentIndex);
                myIndex = myParentIndex;
            }
        }

        private void HeapifyDownFromIndex(int index)
        {
            while (true)
            {
                int left = GetChildLeftIndex(index);
                int right = GetChildRightIndex(index);
                int largest = index;

                if (left <= _heapEndIndex && _array[left].CompareTo(_array[largest]) > 0)
                    largest = left;

                if (right <= _heapEndIndex && _array[right].CompareTo(_array[largest]) > 0)
                    largest = right;

                if (largest == index) break;

                Swap(index, largest);
                index = largest;
            }
        }

        private int GetChildLeftIndex(int i)
        {
            return i * 2;
        }

        private int GetChildRightIndex(int i)
        {
            return i * 2 + 1;
        }

        private int GetParentIndex(int i)
        {
            return i / 2;
        }

        #endregion

        #region Array operations
        private void ExpandArray()
        {
            int arrayLength = GetNextPowerOfTwo(_array.Length);

            int newLength = (arrayLength - 1) * 2 + 1;
            T[] newArray = new T[newLength];

            for (int i = 0; i < _array.Length; i++)
            {
                newArray[i] = _array[i];
            }

            _array = newArray;
        }

        private void ShrinkArray()
        {
            int arrayLength = Math.Max(GetPreviousPowerOfTwo(_array.Length), _desiredCapacity);

            int newLength = (arrayLength - 1) * 2 + 1;
            T[] newArray = new T[newLength];

            for (int i = 0; i <= _heapEndIndex; i++)
            {
                newArray[i] = _array[i];
            }

            _array = newArray;
        }

        private void Swap(int i, int j)
        {
            (_array[j], _array[i]) = (_array[i], _array[j]);
        }
        #endregion

        #region Math helpers
        private int GetNextPowerOfTwo(int x)
        {
            int power = 1;
            while (power <= x)
            {
                power <<= 1;
            }
            return power;
        }

        private int GetPreviousPowerOfTwo(int x)
        {
            return GetNextPowerOfTwo(x) / 4; 
        }

        private bool IsPowerOfTwo(int x)
        {
            return (x > 0) && ((x & (x - 1)) == 0);
        }
        #endregion

        public bool Equals(MaxHeap<T> other)
        {
            if (other.Count != Count) return false;

            for (int i = 0; i < Count; i++)
            {
                if (other.TreeArray[i].CompareTo(TreeArray[i]) != 0) return false;
            }

            return true;
        }
    }
}