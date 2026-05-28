using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomDescendingOrder
{
    public class DescendingSorter
    {
        public int[] Data { get; private set; } //encapsulated property to hold the data to be sorted

        public DescendingSorter(int[] input) //constructor
        {
            Data = input;
        }

        public void ApplySort() //custom descending sort method using selection sort algorithm
        {
            if (Data == null || Data.Length <= 1) return;

            for (int i = 0; i < Data.Length - 1; i++)
            {
                int maxIndex = i;
                for (int j = i + 1; j < Data.Length; j++)
                {
                    if (Data[j] > Data[maxIndex]) //for descending, find LARGEST element
                    {
                        maxIndex = j;
                    }
                }
                int temp = Data[maxIndex]; //swap found largest element with the first element of the unsorted part
                Data[maxIndex] = Data[i];
                Data[i] = temp;
            }
        }
    }
}
