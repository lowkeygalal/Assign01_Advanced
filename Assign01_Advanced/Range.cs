using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assign01_Advanced
{
    internal class Range<T>  where T : IComparable<T> 
    {
        public T Maximum { get; set; }
        public T Minimum { get; set; }
        public Range(T Min,T Max)
        {
            Maximum = Max;
            Minimum = Min;


        }

        public bool IsInRange(T R)
        {
            if((R.CompareTo(Minimum) >=0 && R.CompareTo(Maximum)<=0) )
            {
                return true;

            }
            return false;

        }

        //this method i didn't know how to do it so i asked ChatGPT and he told me to use dynamic to deal with T
        public dynamic Length()
        {
            dynamic A = Maximum;
            dynamic B = Minimum;

            return A-B ;
            

        }






       
    }
}
