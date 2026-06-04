using System;

namespace General.DataStructures.BST
{
    public class AVLTreeNode<T> where T : IComparable<T>
    {
        public T Value;

        /// <summary>
        /// [-1, 0, 1] -> fine; 
        ///
        /// used to describe the leanage of the node, 
        /// calculated by (Left.Height - Right.Height)
        /// </summary>
        public int BalanceFactor
        {
            get
            {
                int leftHeight = Left != null ? Left.Height : 0;
                int rightHeight = Right != null ? Right.Height : 0;

                return leftHeight - rightHeight;
            }
        } 

        public AVLTreeNode<T> Left
        {
            get
            {
                return _left;
            }
            set
            {
                _left = value;
                if (_left != null) _left.Parent = this;
            }
        }

        public AVLTreeNode<T> Right
        {
            get
            {
                return _right;
            }
            set
            {
                _right = value;
                if (_right != null) _right.Parent = this;
            }
        }

        public int Height = 1;

        public AVLTreeNode<T> Parent;

        private AVLTreeNode<T> _left;
        private AVLTreeNode<T> _right;

        public AVLTreeNode(T value)
        {
            Value = value;
        }

        public bool Contains(T value)
        {
            int comparison = Value.CompareTo(value);

            if (comparison == 0) return true;

            if (comparison < 0)
            {
                return Right != null && Right.Contains(value);
            }

            return Left != null && Left.Contains(value);
        }
    }

}