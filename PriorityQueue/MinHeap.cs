using System;

namespace General.DataStructures.PriorityQueue
{
    public class MinHeap<T> : IEquatable<MinHeap<T>> where T : IComparable<T>
    {
        private T[] _array;

        private int _desiredCapacity;
        private int _heapEndIndex = 0;

        internal T[] TreeArray
        {
            get
            {
                return _array;
            }
        }

        public int Count
        {
            get
            {
                return _heapEndIndex;
            }
        }

        public MinHeap(int capacity = 2)
        {
            _desiredCapacity = capacity;
            _array = new T[capacity + 1];
        }

        public void Push(T x)
        {
            int currentIndex = _heapEndIndex + 1;

            if (_array.Length == currentIndex) ExpandArray();

            _array[currentIndex] = x;
            _heapEndIndex++;

            HeapifyUp();
        }

        public T Peek()
        {
            if (Count == 0) throw new($"Heap is empty.");
            return _array[1];
        }

        public T Pop()
        {
            var output = Peek();
            
            Swap(1, _heapEndIndex);
            _heapEndIndex--;

            if (_heapEndIndex * 2 < _array.Length 
            && IsPowerOfTwo(_heapEndIndex))
            {
                ShrinkArray();
            }

            HeapifyDownFromIndex(1);

            return output;
        }

        public void Heapify(T[] array)
        {
            // make copy
            T[] copy = new T[array.Length + 1];

            for (int i = 0; i < array.Length; i++)
            {
                copy[i + 1] = array[i];
            }

            _array = copy;
            _heapEndIndex = array.Length;

            for (int i = _heapEndIndex / 2; i >= 1; i--)
            {
                HeapifyDownFromIndex(i);
            }
        }

        #region Internal heap operations

        private void HeapifyUp()
        {
            int myIndex = _heapEndIndex;
            var myVal = _array[_heapEndIndex];

            while (myIndex > 1)
            {
                var myParentIndex = GetParentIndex(myIndex);

                if (_array[myParentIndex].CompareTo(myVal) <= 0) break;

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
                int smallest = index;

                if (left <= _heapEndIndex && _array[left].CompareTo(_array[smallest]) < 0)
                    smallest = left;

                if (right <= _heapEndIndex && _array[right].CompareTo(_array[smallest]) < 0)
                    smallest = right;

                if (smallest == index) break; // value didnt change, valid heap

                Swap(index, smallest);
                index = smallest;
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
                power <<= 1; // divide by 2, shift first bit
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

        public bool Equals(MinHeap<T> other)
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