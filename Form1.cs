using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp4
{
    public partial class Form1 : Form
    {
        int s = 0;
        int m = 0;
        int h = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            timer1.Stop();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            s++;
            if(s==60)
            {
                s = 0;
                m++;
            }
            if(m==60)
            {
                m = 0;
                h++;
            }
            label1.Text = string.Format("{0:00}:{1:00}:{2:00}", h, m, s);
        }
    }
}
