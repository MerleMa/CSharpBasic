using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TestWinform
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //HashList<string> hashlist = new HashList<string>();
            //List<string> set = new List<string>();
            //set.Add("111");
            //set.Add("111");
            //set.Add("222");
            //List<string> set2 = new List<string>();
            //set.Add("333");
            //set.Add("11441");
            //set.Add("222");
            //string msg = null;
            //hashlist.AddList(set);
            //hashlist.AddList(set2);
            //hashlist.Add(Convert.ToByte(30).ToString());
            //foreach (string item in hashlist)
            //{
            //    msg += item + "\r\n";
            //}
            //MessageBox.Show(msg);
            MessageBox.Show(((uint)"马"[0]%399).ToString());
        }
    }
}
