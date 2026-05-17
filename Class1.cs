using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance_in_OOp
{
    internal class Ali
    {
        public string Name;
        public string Class;
        public int RollNo;
        public int Age;
        public string introduction()
        {
                       return $"His name is {Name} \nhe is from class {Class}.\nHis roll number is {RollNo} \nHis {Age} years old.";
        }
    }

}
