using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Diagnostics;
using System.Threading;

namespace JCWMSListener
{
    public partial class ThreadListener : DevExpress.XtraEditors.XtraForm
    {
        public ThreadListener()
        {
            InitializeComponent();
        }

        private void Listener_Tick(object sender, EventArgs e)
        {
            Process[] ps = Process.GetProcesses();
            foreach (Process p in ps)
            {
                string info = "";
                try
                {
                    if (p.ProcessName.Contains("JCWMS"))
                    {
                        dgThreadInfo.Rows.Clear();
                        LcNum.Text = Process.GetProcessesByName(p.ProcessName)[0].Threads.Count.ToString();
                        SetProccessWorkingTime(Process.GetProcessesByName(p.ProcessName)[0]);
                        int i = 0;
                        foreach (ProcessThread item in Process.GetProcessesByName(p.ProcessName)[0].Threads)
                        {
                            dgThreadInfo.Rows.Add();
                            dgThreadInfo.Rows[i].Cells[0].Value = item.Id;
                            dgThreadInfo.Rows[i++].Cells[1].Value = item.ThreadState;
                        }
                    }
                }
                catch (Exception ex)
                {
                    info = ex.Message;
                }
            }
        }

        private void SetProccessWorkingTime(Process p)
        {
            LcDay.Text = (DateTime.Now - p.StartTime).Days.ToString();
            LcHour.Text = (DateTime.Now - p.StartTime).Hours.ToString();
            LcMinute.Text = (DateTime.Now - p.StartTime).Minutes.ToString();
            LcSecond.Text = (DateTime.Now - p.StartTime).Seconds.ToString();
        }

        private void ThreadListener_Load(object sender, EventArgs e)
        {
            //this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            //this.BackColor = Color.White;
            //this.TransparencyKey = this.BackColor;
        }
    }
}
