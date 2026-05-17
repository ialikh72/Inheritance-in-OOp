using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inheritance_in_OOp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Ali ali = new Ali();
            ali.Name = "Ali";
            ali.Class = "10th";
            ali.RollNo = 1;
            ali.Age = 15;
label1.Text = ali.introduction();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Ubaid ubaid = new Ubaid();
            ubaid.Name = "Ubaid";
            ubaid.Class = "10th";
            ubaid.RollNo = 2;
            ubaid.Age = 15;
            ubaid.section = "A";
            label1.Text = ubaid.introduction();
        }
    }
}
