using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkshopWeek4
{
    public class ParameterDemo
    {
        // Using ref parameter
        public void Increase(ref int number)
        {
            number += 10;
        }

        // Using out parameter
        public void GetFullName(out string fullname)
        {
            fullname = "Pukar Bohara";
        }

        // Using params parameter
        public int SumAll(params int[] numbers)
        {
            int sum = 0;
            foreach (int num in numbers)
            {
                sum += num;
            }
            return sum;
        }
    }
}
