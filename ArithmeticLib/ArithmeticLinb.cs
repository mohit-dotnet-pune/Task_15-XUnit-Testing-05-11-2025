using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArithmeticLib
{
    public class ArithmeticLinb
    {
        public  int SumOfTwoNumbers(int num1, int num2) =>  num1 + num2;   
        public  int DifferenceOfTwoNumbers(int num1, int num2) =>  num1 - num2;   
        public  int ProductOfTwoNumbers(int num1, int num2) =>  num1 * num2;   
        public  double DivisionOfTwoNumbers(int num1, int num2)
        {
            if(num2 == 0)
            {
                throw new DivideByZeroException("Cannot divide by zero");
            }
            return (double)num1/num2;
        }   
    }
}
