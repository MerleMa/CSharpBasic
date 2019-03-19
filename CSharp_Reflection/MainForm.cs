#define Debug
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Reflection;
using System.Threading;
using Net.Core.Files;
using System.IO;
using Net.Core.Logs;

namespace CSharp_Reflection
{
    public partial class MainForm : Form
    {

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            //System.Timers.Timer Ts = new System.Timers.Timer();
            //Ts.Interval = 1000;
            //Ts.AutoReset = true;
            //Ts.Elapsed += WriteValue;
            //Ts.Start();         

           
         Process[] ps = Process.GetProcesses();
         foreach (Process p in ps)
         {
             string info = "";
             try
             {
                 if (p.ProcessName.Contains("JCWMS"))
                 {
                     info = p.Id + "|" + p.ProcessName + "|" + Process.GetProcessesByName(p.ProcessName)[0].Threads.Count + "\r\n";
                     richTextBox1.Text += info;
                 }
             }
             catch (Exception ex)
             {
                 info = ex.Message;
             }
             Console.WriteLine(info);
         }
        }

        private void WriteValue(object source, System.Timers.ElapsedEventArgs e)
        {
            Logger.WorkLog("TestLog-->" + DateTime.Now.ToString());
            Logger.WarningLog("TestLog-->" + DateTime.Now.ToString());
            Logger.ErrorLog("TestLog-->" + DateTime.Now.ToString());

            LoggerHtm.WorkLog("TestLog-->" + DateTime.Now.ToString());
            LoggerHtm.WarningLog("TestLog-->" + DateTime.Now.ToString());
            LoggerHtm.ErrorLog("TestLog-->" + DateTime.Now.ToString());

        }
        static DateTime Time1 = new DateTime();
        

        private void execute()
        {
            Dictionary<string, string> Dic = new Dictionary<string, string>();
            Dic["Math"] = "142";
            Dic["English"] = "95";
            Dic["YuWen"] = "93";
            INIFileOperatorPro.IniWriteValue("Grade", "Merle", Dic);
            Dic["Math"] = "142";
            Dic["English"] = "95";
            Dic["YuWen"] = "93";
            INIFileOperatorPro.IniWriteValue("Grade", "Join", Dic);
            Dic["Math"] = "142";
            Dic["English"] = "95";
            Dic["YuWen"] = "93";
            INIFileOperatorPro.IniWriteValue("Grade", "Bruth", Dic);
            //INIFileOperatorPro.INIDeleteValue("Grade", "Merle");
            INIFileOperatorPro.INIDeleteValue("Grade", "Bruth", "Math");
            richTextBox1.Text = FileOperation.ReadFile(System.Windows.Forms.Application.StartupPath + "\\Test.ini");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            execute();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            File.Delete(System.Windows.Forms.Application.StartupPath + "\\Test.ini");
        }

    }
}
