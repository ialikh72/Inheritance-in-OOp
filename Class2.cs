using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance_in_OOp
{
    internal class Ubaid:Ali
    {
        public string section;
        public string introduction()
        {
            return $"His name is {Name} \nhe is from class {Class}.\nHis roll number is {RollNo} \nHis {Age} years old.\nHe is from section {section}";
        }
    }
}
