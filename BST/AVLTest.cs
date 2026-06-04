using UnityEngine;

namespace General.DataStructures.BST
{
    public class AVLTest : MonoBehaviour
    {
        const int arrayLengthMin = 5;
        const int arrayLengthMax = 100;

        const float numMin = -9999;
        const float numMax = 9999;

        const int numTest = 99;

        void Awake()
        {
            Debug.Log("Test AVL Tree");

            for (int testNum = 1; testNum < numTest + 1; testNum++)
            {
                if (!Test(testNum)) return;
            }

            Debug.Log("Test success");
        }

        bool Test(int testNumber)
        {
            int length = Random.Range(arrayLengthMin, arrayLengthMax);

            float[] nums = new float[length];
            AVLTree<float> tree = new();

            bool failed = false;

            for (int i = 0; i < length; i++)
            {
                nums[i] = Random.Range(numMin, numMax);
                tree.Add(nums[i]);

                if (!tree.Contains(nums[i])) failed = true;
            }

            if (failed)
            {
                Debug.LogError($"Error test {testNumber}!!!");

                var arr = "";

                foreach (float num in nums) arr += num.ToString() + " ";

                Debug.LogError(arr);

                return false;
            }

            

            return !failed;
        }
    }
}