using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assign01_Advanced
{
    internal class BubbleSortClass
    {
        public static void BubbleSort(ref int[] Arr)
        {
            
            for(int i=0; i<Arr.Length-1;i++)
            {
                bool IsSwapped = false;
                for (int j=0 ; j<Arr.Length - 1 - i ;j++)
                {
                    if (Arr[j] > Arr[j+1])
                    {
                        int Temp = Arr[j];
                        Arr[j]=Arr[j+1];
                        Arr[j+1]=Temp;
                        IsSwapped=true;
                    }

                }
                if(!IsSwapped)
                {
                    break;
                }

            }

        }

    }
}
