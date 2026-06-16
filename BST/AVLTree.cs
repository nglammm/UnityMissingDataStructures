using System;
using System.Collections;
using System.Collections.Generic;

namespace General.DataStructures.BST
{
    public class AVLTree<T> : IEnumerable<T> where T : IComparable<T>
    {
        // we will always lean to the right successor 
        // (max value smaller than current)
        public AVLTreeNode<T> Root;

        protected int _numOfNodes = 0;

        /// <summary>
        /// The height of the tree
        /// </summary>
        public int Height => Root?.Height ?? 0;

        /// <summary>
        /// The total number of nodes in the tree.
        /// </summary>
        public int Count => _numOfNodes;

        public bool Add(T value)
        {
            if (Root == null) // edge case for no root
            {
                Root = new AVLTreeNode<T>(value);
                return true;
            }

            var closestNode = GetClosestNode(value, Root, null);

            if (closestNode.Value.CompareTo(value) == 0) return false;
            
            var newNode = new AVLTreeNode<T>(value);

            // assign this node to the closest node
            if (value.CompareTo(closestNode.Value) > 0)
            {
                // there should be no right node here, so assign new
                closestNode.Right = newNode;
            }
            else closestNode.Left = newNode; // same to this node over here

            RotateIfNeeded(newNode);

            _numOfNodes++;

            return true;
        }

        public bool Contains(T value)
        {
            return Root != null && Root.Contains(value);
        }

        public bool Remove(T value)
        {
            if (Count == 0) return false; // edge case for 0 nodes

            if (Count == 1) // edge case for only 1 node
            {
                if (value.CompareTo(Root.Value) == 0)
                {
                    Root = null;
                    return true;
                }

                return false;
            }

            var node = GetClosestNode(value, Root, null);

            if (node.Value.CompareTo(value) != 0) return false;

            if (node.Left != null && node.Right != null)
            {
                var successor = GetSuccessor(node);
                node.Value = successor.Value; // copy value
                node = successor;
            }

            var replacement = node.Left ?? node.Right;
            var parent = node.Parent;

            if (parent == null)
            {
                Root = replacement;
                if (Root != null) Root.Parent = null;
            }
            else
            {
                if (parent.Left == node) parent.Left = replacement;
                else parent.Right = replacement;
            }

            RotateIfNeeded(replacement ?? parent);

            _numOfNodes--;

            return true;
        }

        public T GetMin()
        {
            if (Root == null) return default;

            var current = Root;

            while (current.Left != null)
            {
                current = current.Left;
            }

            return current.Value;
        }

        public T GetMax()
        {
            if (Root == null) return default;
            
            var current = Root;

            while (current.Right != null)
            {
                current = current.Right;
            }

            return current.Value;
        }

        private AVLTreeNode<T> GetClosestNode(T value, AVLTreeNode<T> node, AVLTreeNode<T> from)
        {
            if (node == null)
            {
                return from;
            }

            if (node.Value.CompareTo(value) == 0) return node;

            // go to the correct node
            if (value.CompareTo(node.Value) > 0)
            {
                // right
                return GetClosestNode(value, node.Right, node);
            }
            
            // left
            return GetClosestNode(value, node.Left, node);
        }

        private void UpdateHeights(AVLTreeNode<T> fromNode)
        {
            var parent = fromNode;

            // update height
            while (parent != null)
            {
                int heightLeft = parent.Left != null ? parent.Left.Height : 0;
                int heightRight = parent.Right != null ? parent.Right.Height : 0;

                int newHeight = Math.Max(heightLeft, heightRight) + 1;
                
                if (parent.Height == newHeight)
                    break;

                parent.Height = newHeight;
                parent = parent.Parent;
            }
        }

        private AVLTreeNode<T> GetSuccessor(AVLTreeNode<T> node)
        {
            // go left once, then right as far as possible
            var current = node.Left;
            if (current == null) return node;

            while (current.Right != null)
            {
                current = current.Right;
            }
            return current;
        }

        private void RotateIfNeeded(AVLTreeNode<T> node)
        {
            UpdateHeights(node);
            AVLTreeNode<T> current = node;

            while (current != null)
            {
                UpdateNodeHeight(current); 

                if (current.BalanceFactor >= 2)
                {
                    if (current.Left.BalanceFactor >= 0) LLRotate(current);
                    else LRRotate(current);
                }
                else if (current.BalanceFactor <= -2)
                {
                    if (current.Right.BalanceFactor <= 0) RRRotate(current);
                    else RLRotate(current);
                }
                current = current.Parent;
            }
        }

        private void LLRotate(AVLTreeNode<T> nodeA)
        {
            var nodeB = nodeA.Left;
            var nodeAParent = nodeA.Parent;

            if (nodeAParent == null) 
            {
                Root = nodeB;
                nodeB.Parent = null;
            }
            else if (nodeAParent.Left == nodeA) nodeAParent.Left = nodeB;
            else nodeAParent.Right = nodeB;

            var nodeBR = nodeB.Right;

            nodeB.Right = nodeA;

            nodeA.Left = nodeBR;

            UpdateNodeHeight(nodeA);
            UpdateNodeHeight(nodeB);
        }

        private void RRRotate(AVLTreeNode<T> nodeA)
        {
            var nodeB = nodeA.Right;
            var nodeAParent = nodeA.Parent;

            if (nodeAParent == null) 
            {
                Root = nodeB;
                nodeB.Parent = null;
            }
            else if (nodeAParent.Left == nodeA) nodeAParent.Left = nodeB;
            else nodeAParent.Right = nodeB;

            var nodeBL = nodeB.Left;

            nodeB.Left = nodeA;

            nodeA.Right = nodeBL;

            UpdateNodeHeight(nodeA);
            UpdateNodeHeight(nodeB);
        }

        private void LRRotate(AVLTreeNode<T> nodeA)
        {
            RRRotate(nodeA.Left);
            LLRotate(nodeA);
        }

        private void RLRotate(AVLTreeNode<T> nodeA)
        {
            LLRotate(nodeA.Right);
            RRRotate(nodeA);
        }

        private void UpdateNodeHeight(AVLTreeNode<T> node)
        {
            int hL = node.Left?.Height ?? 0;
            int hR = node.Right?.Height ?? 0;
            node.Height = Math.Max(hL, hR) + 1;
        }

        // for min
        public IEnumerable<T> GetAscending()
        {
            Stack<AVLTreeNode<T>> stack = new();
            var current = Root;

            while (current != null || stack.Count > 0)
            {
                // go left as far as possible
                while (current != null)
                {
                    stack.Push(current);
                    current = current.Left;
                }

                current = stack.Pop();
                // return it
                yield return current.Value;
                current = current.Right;
            }
        }

        // for max
        public IEnumerable<T> GetDescending()
        {
            Stack<AVLTreeNode<T>> stack = new();
            var current = Root;

            while (current != null || stack.Count > 0)
            {
                // go right as far as possible
                while (current != null)
                {
                    stack.Push(current);
                    current = current.Right;
                }

                current = stack.Pop();
                // return it
                yield return current.Value;
                current = current.Left;
            }
        }

        public IEnumerator<T> GetEnumerator()
        {
            return GetAscending().GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
